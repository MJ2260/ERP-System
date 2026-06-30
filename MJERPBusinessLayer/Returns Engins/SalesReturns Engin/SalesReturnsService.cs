using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Entities;
using MJERPBusinessLayer.AuditLog_Engine;
using MJERPBusinessLayer.Common;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Financial_Engine;
using MJERPBusinessLayer.Inventory_Engine;
using MJERPBusinessLayer.Sales_Engine;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Returns_Engins.SalesReturns_Engin
{
    public class SalesReturnsService
    {

        public static List<SalesReturnItemDTO> GetInvoiceItemsForReturn(int invoiceId)
        {
            return SalesReturnsDAL.GetInvoiceItemsForReturn(invoiceId);
        }
        public List<SalesReturn> GetReturnsByInvoiceID(int SalesReturnID)
        {
            return SalesReturnsDAL.GetReturnsByInvoiceID(SalesReturnID);
        }

        public static SalesReturn GetSalesReturnByID(int SalesReturnID)
        {
            return SalesReturnsDAL.GetSalesReturnByID(SalesReturnID);
        }

        public List<SalesReturnItem> GetSalesItems(int SalesReturnItemID)
        {
            return SalesReturnItemsDAL.GetItemsBySalesReturnID(SalesReturnItemID);
        }



            public static OperationResult CreateSalesReturns(SalesReturn salesReturn)
            {
                // ================= VALIDATION =================

                if (salesReturn == null) 
                    return OperationResult.Fail("لا يوجد بيانات");

                var invoice = SalesInvoicesService.GetSalesInvoiceByID(salesReturn.SalesInvoiceID);
                if (invoice == null)
                    return OperationResult.Fail("لا توجد هذه الفاتورة");

                if (UsersService.GetUserById(salesReturn.CreatedByUserID) == null)
                    return OperationResult.Fail("معرف المستخدم غير صالح");

                if (salesReturn.Items == null || salesReturn.Items.Count == 0)
                    return OperationResult.Fail("لا يوجد عناصر");

                decimal totalAmount = 0;

                foreach (var item in salesReturn.Items)
                {
                    var invoiceItem = SalesInvoicesService.GetItemBySalesInvoiceItemID(item.SalesInvoiceItemID);

                    if (invoiceItem == null)
                        return OperationResult.Fail("العنصر غير موجود في الفاتورة");

                    if (item.Quantity <= 0)
                        return OperationResult.Fail("يجب ان تكون الكمية اكبر من 0");

                    decimal returnedQty = SalesReturnItemsDAL.GetTotalReturnedQuantity(item.SalesInvoiceItemID);
                    decimal remainingQty = invoiceItem.Quantity - returnedQty;

                    if (item.Quantity > remainingQty)
                        return OperationResult.Fail("الكمية المرجعة اكبر من المتبقي");

                    if (item.ConditionStatus != "Good" && item.ConditionStatus != "Damaged")
                        return OperationResult.Fail("حالة غير صالحة");

                    if (item.ConditionStatus == "Damaged" && item.AdjustmentTypeID == null)
                        return OperationResult.Fail("يجب تحديد نوع الضرر");

                    if (item.ConditionStatus == "Good" && item.AdjustmentTypeID != null)
                        return OperationResult.Fail("لا يجوز تحديد نوع ضرر لمنتج سليم");

                // ✅ هسة السيرفيس راح ياخذ السعر الصافي (الـ 158) الجاي من الواجهة مباشرة ويجمعه
                totalAmount += item.TotalPrice;
            }

                salesReturn.ReturnDate = DateTime.Now;
                salesReturn.TotalReturnAmount = totalAmount;
            decimal balance =
FinancialTransactionsService
.GetCashBoxBalance
(salesReturn.CashBox
);

            if (balance < salesReturn.TotalReturnAmount)
            {
                return OperationResult.Fail
                (
                    "لا يوجد رصيد كافٍ في الصندوق"
                );
            }
            // ================= TRANSACTION =================

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                {
                    connection.Open();
                    SqlTransaction transaction = connection.BeginTransaction();

                    try
                    {
                        // ===== 1. Insert Header =====
                        int returnID = SalesReturnsDAL.Insert(salesReturn, connection, transaction);
                        if (returnID <= 0)
                            throw new Exception("فشل إنشاء المرتجع");

                        // ===== Services =====
                        StockMovementsService movementService = new StockMovementsService();
                        StockService stockService = new StockService();
                        StockAdjustmentsService adjustmentService = new StockAdjustmentsService();
                        FinancialTransactionsService financialService = new FinancialTransactionsService();

                        // ===== 2. Insert Items + Stock =====
                        foreach (var item in salesReturn.Items)
                        {
                            item.SalesReturnID = returnID;

                            int itemID = SalesReturnItemsDAL.Insert(item, connection, transaction);
                            if (itemID <= 0)
                                throw new Exception("فشل إدخال عنصر");

                            item.SalesReturnItemID = itemID;
                        bool returnApplied =
    SalesInvoicesService
    .ApplyReturnToInvoiceItem(
        item.SalesInvoiceItemID,
        item.Quantity,
        connection,
        transaction);

                        if (!returnApplied)
                            throw new Exception(
                                "فشل تحديث الكمية المرجعة");

                        if (item.ConditionStatus == "Good")
                            {
                                // ===== Stock IN =====
                                StockMovement movement = new StockMovement
                                {
                                    VariantID = item.VariantID,
                                    WarehouseID = invoice.WarehouseID,
                                    MovementTypeID = 5,
                                    Quantity = item.Quantity,
                                    UnitID =
        item.UnitID,
                                    ReferenceID = itemID,
                                    ReferenceTypeID = 5,
                                    CreatedDate = DateTime.Now,
                                    CreatedByUserID = salesReturn.CreatedByUserID,
                                    Notes = salesReturn.Notes
                                };

                                var moveResult = movementService.CreateMovement(movement, connection, transaction);
                                if (!moveResult.Success)
                                    throw new Exception(moveResult.Message);

                                var stockResult = stockService.ApplyMovement(movement, connection, transaction);
                                if (!stockResult.Success)
                                    throw new Exception(stockResult.Message);
                            }
                        }

                        // ===== 3. Adjustment (Grouping) =====
                        var damagedGroups = salesReturn.Items
                            .Where(i => i.ConditionStatus == "Damaged")
                            .GroupBy(i => i.AdjustmentTypeID);
                    
                        foreach (var group in damagedGroups)
                        {
                            StockAdjustment adjustment =
         new StockAdjustment
         {
             AdjustmentTypeID = group.Key.Value,
             MovementTypeID = 8,
             WarehouseID =
             invoice.WarehouseID,

             AdjustmentDate =
             DateTime.Now,

             CreatedByUserID =
             salesReturn.CreatedByUserID,
             AffectStock = false,
             Items =
             group.Select(i =>
                 new StockAdjustmentItem
                 {
                     VariantID =
                         i.VariantID,
                     UnitID =
        i.UnitID,
                     QuantityDifference =
                         -i.Quantity,

                     Notes =
                         "Damaged Return"
                 })
             .ToList()
         };

                            var adjResult = adjustmentService.CreateAdjustment(adjustment, connection, transaction);
                            if (!adjResult.Success)
                                throw new Exception(adjResult.Message);
                        }

                        // ===== 4. Financial =====
                        var paymentType = PaymentTypesService.GetByID(invoice.PaymentTypeID);

                        FinancialTransaction financial = new FinancialTransaction
                        {
                            CustomerID=invoice.CustomerID,
                            TransactionDate = DateTime.Now,
                            Amount = salesReturn.TotalReturnAmount,
                            ReferenceID = returnID,
                            ReferenceTypeID = 5,
                            CreatedByUserID = salesReturn.CreatedByUserID,
                            FinancialTransactionTypeID = 3,
                            Notes = $"Return for Invoice #{invoice.InvoiceNumber}"
                        };

                        if (paymentType.IsImmediatePayment)
                            financial.CashBoxID = salesReturn.CashBox;
                        else
                            financial.CashBoxID = 0;

                        var finResult = financialService.CreateFinancialTransaction(financial, connection, transaction);
                        if (!finResult.Success)
                            throw new Exception(finResult.Message);
                
                    
                    AuditLogService auditService = new AuditLogService();

                        AuditLog log = new AuditLog
                        {
                            TableName = "SalesReturns",
                            RecordID = returnID,
                            ActionType = "Insert",
                            OldValue = null,
                            NewValue = $"إرجاع بيع للفاتورة #{invoice.InvoiceNumber} بقيمة {salesReturn.TotalReturnAmount}",
                            ActionDate = DateTime.Now,
                            PerformedByUserID = salesReturn.CreatedByUserID
                        };

                        var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                        if (!auditResult.Success)
                            throw new Exception(auditResult.Message);
                        // ===== 5. Commit =====
                        transaction.Commit();

                        return OperationResult.Ok("تمت عملية الإرجاع بنجاح");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return OperationResult.Fail(ex.Message);
                    }
                }
            }



    }
}
