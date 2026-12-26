using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using Entities;
using MJERPBusinessLayer.AuditLog_Engine;
using MJERPBusinessLayer.Common;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Financial_Engine;
using MJERPBusinessLayer.Inventory_Engine;
using MJERPBusinessLayer.Product_Engine;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Purchase_Engine
{
    public class PurchaseInvoicesService
    {
       
        public static decimal GetTotalDebt()
        {
            return PurchaseInvoicesDAL.GetTotalDebt();
        }
        public static List<PurchaseInvoice> GetAllPurchaseInvoices()
        {
            return PurchaseInvoicesDAL.GetAllPurchaseInvoices();
        }

        public static PurchaseInvoice GetPurchaseInvoiceByInvoiceNumber(string invoiceNumber)
        {
            return PurchaseInvoicesDAL.GetPurchaseInvoiceByInvoiceNumber(invoiceNumber);
        }
        public static PurchaseInvoice GetPurchaseInvoiceByID(int purchaseInvoiceID)
        {
            return PurchaseInvoicesDAL.GetPurchaseInvoiceByID(purchaseInvoiceID);
        }
        public static PurchaseInvoiceItem GetItemByPurchaseInvoiceItemID(int id)
        {
            return PurchaseInvoiceItemsDAL.GetItemByPurchaseInvoiceItemID(id);
        }
        public List<PurchaseInvoiceItem> GetPurchaseItems(int purchaseInvoiceID)
        {
            return PurchaseInvoiceItemsDAL.GetItemsByPurchaseInvoiceID(purchaseInvoiceID);
        }
        public static string GenerateInvoiceNumber()
        {
            string lastInvoice = PurchaseInvoicesDAL.GetLastInvoiceNumber();

            int nextNumber = 1;

            if (!string.IsNullOrEmpty(lastInvoice))
            {
                string[] parts = lastInvoice.Split('-');

                if (parts.Length == 3 && int.TryParse(parts[2], out int lastSequence))
                {
                    nextNumber = lastSequence + 1;
                }
            }

            string year = DateTime.Now.Year.ToString();

            return $"PUR-{year}-{nextNumber.ToString("D5")}";
        }
        public OperationResult PaySupplier(PurchaseInvoice purchase, decimal amount)
        {
            if (purchase == null)
                return OperationResult.Fail("بيانات غير صالحة");

            if (amount <= 0)
                return OperationResult.Fail("المبلغ يجب أن يكون أكبر من صفر");

            if (purchase.RemainingAmount <= 0)
                return OperationResult.Fail("الفاتورة مسددة بالكامل");

            if (amount > purchase.RemainingAmount)
                return OperationResult.Fail("المبلغ أكبر من المتبقي");

            if (purchase.CashBoxID <= 0)
                return OperationResult.Fail("الصندوق المحدد غير صالح");

            // 🔒 فحص توفر سيولة كافية في الصندوق قبل الدفع للمورد
            var cashBox = CashBoxesService.GetCashBoxBalance(purchase.CashBoxID);
            if (cashBox == null)
                return OperationResult.Fail("الصندوق غير موجود");

            if (amount > cashBox.CurrentBalance)
                return OperationResult.Fail($"لا توجد سيولة كافية في صندوق ({cashBox.CashBoxName})! الرصيد المتاح: {cashBox.CurrentBalance:N0}");

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    purchase.PaidAmount += amount;
                    purchase.RemainingAmount -= amount;

                    bool updated = PurchaseInvoicesDAL.UpdatePayment(
                        purchase,
                        connection,
                        transaction);

                    if (!updated)
                        throw new Exception("فشل تحديث الفاتورة");

                    FinancialTransactionsService financialService = new FinancialTransactionsService();

                    FinancialTransaction financial = new FinancialTransaction
                    {
                        FinancialTransactionTypeID = 10, // SupplierPayment
                        Amount = amount,
                        TransactionDate = DateTime.Now,
                        ReferenceID = purchase.PurchaseInvoiceID,
                        ReferenceTypeID = 2, // PurchaseInvoice
                        CashBoxID = purchase.CashBoxID,
                        CreatedByUserID = purchase.CreatedByUserID,
                        Notes = $"Supplier Payment for Invoice #{purchase.InvoiceNumber}"
                    };

                    var result = financialService.CreateFinancialTransaction(financial, connection, transaction);

                    if (!result.Success)
                        throw new Exception(result.Message);

                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "PurchaseInvoices",
                        RecordID = purchase.PurchaseInvoiceID,
                        ActionType = "Update",
                        NewValue = $"تم دفع {amount} للفاتورة #{purchase.InvoiceNumber}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = purchase.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                    return OperationResult.Ok("تم تسديد المبلغ بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail("فشل التسديد: " + ex.Message);
                }
            }
        
        }
        public OperationResult CreatePurchase(PurchaseInvoice purchase)
        {
            // التحقق من صحة البيانات الأساسية
            if (purchase == null)
                return OperationResult.Fail("بيانات الشراء غير صالحة");

            if (SuppliersService.GetSupplierByID(purchase.SupplierID) == null)
                return OperationResult.Fail("بيانات المورد غير صالحة");

            if (BranchesService.GetBranchByID(purchase.BranchID) == null)
                return OperationResult.Fail("لا يوجد فرع");

            if (UsersService.GetUserById(purchase.CreatedByUserID) == null)
                return OperationResult.Fail("بيانات المستخدم غير صالحة");

            if (purchase.WarehouseID <= 0)
                return OperationResult.Fail("المخزن غير صالح");

            if (purchase.Items == null || purchase.Items.Count == 0)
                return OperationResult.Fail("يجب إضافة أصناف للفاتورة");

            

            var paymentType = PaymentTypesService.GetByID(purchase.PaymentTypeID);

            if (paymentType == null)
                return OperationResult.Fail("طريقة الدفع غير صالحة");

            if (paymentType.IsImmediatePayment && purchase.CashBoxID <= 0)
                return OperationResult.Fail("الصندوق غير صالح");



            // توليد رقم الفاتورة
            purchase.InvoiceNumber = GenerateInvoiceNumber();

            purchase.InvoiceDate = DateTime.Now;

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    purchase.TotalAmount = purchase.Items.Sum(i => i.Quantity * i.UnitPrice);
                    if (purchase.TotalAmount <= 0)
                        throw new Exception("يرجى إدخال قيمة أكبر من صفر");
                    if (paymentType.IsImmediatePayment)
                    {
                        purchase.PaidAmount = purchase.TotalAmount;
                        purchase.RemainingAmount = 0;
                    }
                    else
                    {
                        purchase.PaidAmount = 0;
                        purchase.RemainingAmount = purchase.TotalAmount;
                    }
                    // إدخال فاتورة الشراء
                    int purchaseID = PurchaseInvoicesDAL.Insert(purchase, connection, transaction);

                    if (purchaseID <= 0)
                        throw new Exception("فشل إنشاء فاتورة الشراء");
                    purchase.PurchaseInvoiceID = purchaseID;

                    StockMovementsService movementService = new StockMovementsService();
                    StockService stockService = new StockService();
                    FinancialTransactionsService financialService = new FinancialTransactionsService();

                    VariantUnitPricesService priceService = new VariantUnitPricesService();

                    foreach (var item in purchase.Items)
                    {
                        item.PurchaseInvoiceID = purchaseID;

                        // 🔴 تحقق أساسي
                        if (ProductVariantsService.GetVariantByID(item.VariantID) == null)
                            throw new Exception("الصنف غير موجود");

                        if (UnitsService.GetUnitByID(item.UnitID) == null)
                            throw new Exception("الوحدة غير موجودة");

                        if (item.Quantity <= 0)
                            throw new Exception("الكمية يجب أن تكون أكبر من صفر");

                        if (item.UnitPrice <= 0)
                            throw new Exception("سعر الشراء غير صالح");

                        if (item.SalePrice <= 0)
                            throw new Exception("سعر البيع غير صالح");

                        // 🔥 1️⃣ احسب التوتال هنا (مهم)
                        item.TotalPrice = item.Quantity * item.UnitPrice;

                        // 🔥 2️⃣ خزّن الايتيم
                        int itemID = PurchaseInvoiceItemsDAL.Insert(item, connection, transaction);

                        if (itemID <= 0)
                            throw new Exception("فشل إدخال عنصر الفاتورة");

                        // 🔥 3️⃣ حدّث السعر إذا تغير
                        var result = priceService.UpdatePriceIfChanged(
                            item.VariantID,
                            item.UnitID,
                            item.UnitPrice,
                            item.SalePrice,
                            purchase.CreatedByUserID,
                            connection,
                            transaction);

                        if (!result.Success)
                            throw new Exception(result.Message);

                        // 🔥 4️⃣ حركة المخزون
                        StockMovement movement = new StockMovement
                        {

                            VariantID = item.VariantID,
                            WarehouseID = purchase.WarehouseID,
                            MovementTypeID = 1,
                            Quantity = item.Quantity,
                            ReferenceID = purchaseID,
                            ReferenceTypeID = 2,
                            UnitID = item.UnitID,
                            CreatedDate = DateTime.Now,
                            CreatedByUserID = purchase.CreatedByUserID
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
                            CustomerID = null,
                            FinancialTransactionTypeID = 2, // Purchase
                            Amount = purchase.TotalAmount,
                            TransactionDate = DateTime.Now,
                            ReferenceID = purchase.PurchaseInvoiceID,
                            ReferenceTypeID = 2,
                            CashBoxID = purchase.CashBoxID,
                            CreatedByUserID = purchase.CreatedByUserID,
                            Notes = $"Purchase Invoice #{purchase.InvoiceNumber}"
                        };

                       var financailRsult =  financialService.CreateFinancialTransaction(financial, connection, transaction);

                        if(!financailRsult.Success)
                            throw new Exception(financailRsult.Message);
                        
                    }
                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "PurchaseInvoices",
                        RecordID = purchaseID,
                        ActionType = "Insert",
                        OldValue = null,
                        NewValue = $"فاتورة شراء #{purchase.InvoiceNumber} بقيمة {purchase.TotalAmount} من المورد {purchase.SupplierID}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = purchase.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);
                    transaction.Commit();

                    return OperationResult.Ok("تم إنشاء فاتورة الشراء بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    return OperationResult.Fail("فشل تنفيذ عملية الشراء: " + ex.Message);
                }
            }
        }
    }
}