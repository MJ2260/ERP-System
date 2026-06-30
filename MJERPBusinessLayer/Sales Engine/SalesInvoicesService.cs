using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;
using MJERPBusinessLayer.AuditLog_Engine;
using MJERPBusinessLayer.Common;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Financial_Engine;
using MJERPBusinessLayer.Inventory_Engine;
using MJERPBusinessLayer.Product_Engine;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Sales_Engine
{
    public class SalesInvoicesService
    {
        public List<SalesInvoice> GetAllSalesInvoices()
        {
            return SalesInvoicesDAL.GetAllSalesInvoices();
        }

        public static SalesInvoice GetSalesInvoiceByID(int salesInvoiceID)
        {
            return SalesInvoicesDAL.GetSalesInvoiceByID(salesInvoiceID);
        }

        public static SalesInvoice GetSalesInvoiceByInvoiceNumber(string InvoiceNumber)
        {
            return SalesInvoicesDAL.GetSalesInvoiceByInvoiceNumber(InvoiceNumber);
        }

        public static List<SalesInvoiceItem> GetSalesItems(int salesInvoiceID)
        {
            return SalesInvoiceItemsDAL.GetItemsBySalesInvoiceID(salesInvoiceID);
        }

        public static SalesInvoiceItem GetItemBySalesInvoiceItemID(int salesInvoiceItemID)
        {
            return SalesInvoiceItemsDAL.GetItemBySalesInvoiceItemID(salesInvoiceItemID) ;
        }

        public static string GenerateInvoiceNumber()
        {
            string lastInvoice = SalesInvoicesDAL.GetLastInvoiceNumber();

            int nextNumber = 1;

            if (!string.IsNullOrEmpty(lastInvoice))
            {
                string[] parts = lastInvoice.Split('-');

                if (parts.Length == 3 && int.TryParse(parts[2], out int lastSequence))
                    nextNumber = lastSequence + 1;
            }

            string year = DateTime.Now.Year.ToString();

            return $"SAL-{year}-{nextNumber.ToString("D5")}";
        }
        public OperationResult CreateSale(SalesInvoice sale)
        {

            if (sale == null)
                return OperationResult.Fail("بيانات الفاتورة غير صالحة");

            if (CustomerIService.GetCustomerByID(sale.CustomerID) == null)
                return OperationResult.Fail("الزبون غير موجود");

            if (BranchesService.GetBranchByID(sale.BranchID) == null)
                return OperationResult.Fail("الفرع غير موجود");

            if (UsersService.GetUserById(sale.CreatedByUserID) == null)
                return OperationResult.Fail("المستخدم غير موجود");

            if (sale.WarehouseID <= 0)
                return OperationResult.Fail("المخزن غير صالح");

            if (sale.Items == null || sale.Items.Count == 0)
                return OperationResult.Fail("يجب إضافة أصناف للفاتورة");

            decimal subTotal = 0;

            foreach (var item in sale.Items)
            {

                if (ProductVariantsService.GetVariantByID(item.VariantID) == null)
                    return OperationResult.Fail("الصنف غير موجود");

                if (UnitsService.GetUnitByID(item.UnitID) == null)
                    return OperationResult.Fail("الوحدة غير موجودة");

                if (item.Quantity <= 0)
                    return OperationResult.Fail("الكمية يجب أن تكون أكبر من صفر");


                decimal subtotal = item.Quantity * item.UnitPrice;


                if (item.DiscountValue <= 0)
                {
                    item.DiscountAmount = 0;
                }
                else if (item.DiscountType == 1)
                {
                    item.DiscountAmount = subtotal * item.DiscountValue / 100;
                }
                else
                {
                    item.DiscountAmount = item.DiscountValue;
                }


                if (item.DiscountAmount > subtotal)
                {
                    return OperationResult.Fail(
                        $"قيمة الخصم أكبر من سعر الصنف (VariantID: {item.VariantID})");
                }


                item.TotalPrice = subtotal - item.DiscountAmount;

                subTotal += item.TotalPrice;
            }



            if (sale.InvoiceDiscountValue <= 0)
            {
                sale.InvoiceDiscountAmount = 0;
            }
            else if (sale.InvoiceDiscountType == 1)
            {
                sale.InvoiceDiscountAmount = subTotal * sale.InvoiceDiscountValue / 100;
            }
            else
            {
                sale.InvoiceDiscountAmount = sale.InvoiceDiscountValue;
            }


            if (sale.InvoiceDiscountAmount > subTotal)
            {
                return OperationResult.Fail(
                    "خصم الفاتورة أكبر من مجموع الفاتورة");
            }
            var paymentType = PaymentTypesService.GetByID(sale.PaymentTypeID);

            if (paymentType == null)
                return OperationResult.Fail("طريقة الدفع غير صالحة");

            if (paymentType.IsImmediatePayment && sale.CashBoxID <0)
                return OperationResult.Fail("الصندوق غير صالح");

            sale.TotalAmount = subTotal - sale.InvoiceDiscountAmount;

            sale.InvoiceNumber = GenerateInvoiceNumber();
            sale.InvoiceDate = DateTime.Now;



            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {

                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                try
                {

                    int saleID = SalesInvoicesDAL.Insert(sale, connection, transaction);

                    if (saleID <= 0)
                        throw new Exception("فشل إنشاء الفاتورة");

                    sale.SalesInvoiceID = saleID;

                    StockMovementsService movementService = new StockMovementsService();
                    StockService stockService = new StockService();
                    FinancialTransactionsService financialTransactionsService = new FinancialTransactionsService();




                    foreach (var item in sale.Items)
                    {

                        item.SalesInvoiceID = saleID;
                        var currentPrice =
    VariantUnitPricesDAL
    .GetDefaultPrice(
        item.VariantID,
        item.UnitID,
        connection,
        transaction);

                        if (currentPrice == null)
                        {
                            throw new Exception(
                                "لا يوجد سعر شراء للصنف");
                        }

                        item.CostPrice =
                            currentPrice.PurchasePrice;
                        int itemID = SalesInvoiceItemsDAL.Insert(item, connection, transaction);

                        if (itemID <= 0)
                            throw new Exception("فشل إدخال عنصر الفاتورة");



                        StockMovement movement =
     new StockMovement
     {
         VariantID =
         item.VariantID,

         UnitID =
         item.UnitID,

         WarehouseID =
         sale.WarehouseID,

         MovementTypeID = 2,

         Quantity =
         item.Quantity,

         ReferenceID =
         saleID,

         ReferenceTypeID = 1,

         CreatedDate =
         DateTime.Now,

         CreatedByUserID =
         sale.CreatedByUserID
     };


                        var movementResult = movementService.CreateMovement(
                            movement,
                            connection,
                            transaction);


                        if (!movementResult.Success)
                            throw new Exception(movementResult.Message);



                        var stockResult = stockService.ApplyMovement(
                            movement,
                            connection,
                            transaction);


                        if (!stockResult.Success)
                            throw new Exception(stockResult.Message);
                    }
                    
                    if (paymentType.IsImmediatePayment)
                    {
                        FinancialTransaction financial = new FinancialTransaction
                        {
                            CustomerID = sale.CustomerID,
                            FinancialTransactionTypeID = 1,
                            Amount = sale.TotalAmount,
                            TransactionDate = DateTime.Now,
                            ReferenceID = sale.SalesInvoiceID,
                            CreatedByUserID = sale.CreatedByUserID,
                            ReferenceTypeID = 1,
                            CashBoxID = sale.CashBoxID,
                            Notes = $"Sale Invoice #{sale.InvoiceNumber}"
                        };

                        var FinancialResult = financialTransactionsService.CreateFinancialTransaction(financial, connection, transaction);

                        if (!FinancialResult.Success)
                            throw new Exception(FinancialResult.Message);
                    }else
                    {
                        FinancialTransaction financial = new FinancialTransaction
                        {
                            CustomerID=sale.CustomerID,
                            FinancialTransactionTypeID = 7, // 🔥 SaleCredit (اللي ضفناه)
                            Amount = sale.TotalAmount,
                            TransactionDate = DateTime.Now,
                            ReferenceID = sale.SalesInvoiceID,
                            CreatedByUserID = sale.CreatedByUserID,
                            ReferenceTypeID = 1,
                            CashBoxID = 0, // ❗ ماكو كاش
                            Notes = $"Credit Sale Invoice #{sale.InvoiceNumber}"
                        };

                        var result = financialTransactionsService.CreateFinancialTransaction(financial, connection, transaction);

                        if (!result.Success)
                            throw new Exception(result.Message);
                    }

                    // Audit
                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "SalesInvoices",
                        RecordID = saleID,
                        ActionType = "Insert",
                        OldValue = null,
                        NewValue = $"فاتورة بيع رقم {sale.InvoiceNumber} بقيمة {sale.TotalAmount}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = sale.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                    return OperationResult.Ok("تم إنشاء فاتورة البيع بنجاح");

                }
                catch (Exception ex)
                {

                    transaction.Rollback();

                    return OperationResult.Fail("فشل تنفيذ عملية البيع: " + ex.Message);
                }
            }
        }

        public static bool ApplyReturnToInvoiceItem(
    int salesInvoiceItemID,
    decimal quantity,
    SqlConnection connection,
    SqlTransaction transaction)
        {
            return SalesInvoiceItemsDAL
                .ApplyReturnToInvoiceItem(
                    salesInvoiceItemID,
                    quantity,
                    connection,
                    transaction);
        }
        public OperationResult CancelInvoice(int invoiceId)
        {
            SalesInvoice sale = GetSalesInvoiceByID(invoiceId);

            if (sale == null)
                return OperationResult.Fail("لا يوجد فاتورة بهذا الرقم");

            if (sale.StatusID == 2)
                return OperationResult.Fail("الفاتورة ملغية مسبقاً");

            List<SalesInvoiceItem> items =
                SalesInvoiceItemsDAL.GetItemsBySalesInvoiceID(invoiceId);

            if (items == null || items.Count == 0)
                return OperationResult.Fail("الفاتورة لا تحتوي أصناف");

            using (SqlConnection connection =
                new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                StockMovementsService movements = new StockMovementsService();
                StockService stockService = new StockService();
                try
                {

                    foreach (var item in items)
                    {

                        StockMovement movement = new StockMovement
                        {
                            VariantID = item.VariantID,
                            WarehouseID = sale.WarehouseID,
                            MovementTypeID = 10,
                            Quantity = item.Quantity,
                            ReferenceID = sale.SalesInvoiceID,
                            ReferenceTypeID = 1,
                            UnitID = item.UnitID,
                            CreatedDate = DateTime.Now,
                            CreatedByUserID = sale.CreatedByUserID
                        };

                        var movementResult =
                            movements.CreateMovement(
                                movement,
                                connection,
                                transaction);

                        if (!movementResult.Success)
                            throw new Exception(movementResult.Message);


                        var stockResult =
                            stockService.ApplyMovement(
                                movement,
                                connection,
                                transaction);

                        if (!stockResult.Success)
                            throw new Exception(stockResult.Message);

                    }


                      SalesInvoicesDAL.UpdateStatus(
                        sale.SalesInvoiceID,
                        2,
                        connection,
                        transaction);

                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "SalesInvoices",
                        RecordID = sale.SalesInvoiceID,
                        ActionType = "Cancel",
                        OldValue = $"المبلغ: {sale.TotalAmount}",
                        NewValue = "تم إلغاء الفاتورة",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = sale.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                    return OperationResult.Ok("تم إلغاء الفاتورة بنجاح");

                }
                catch (Exception ex)
                {

                    transaction.Rollback();

                    return OperationResult.Fail(
                        "فشل إلغاء الفاتورة: " + ex.Message);

                }
            }
        }
    }
}