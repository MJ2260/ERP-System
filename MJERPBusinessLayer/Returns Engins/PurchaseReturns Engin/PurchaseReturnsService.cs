using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;
using MJERPBusinessLayer.AuditLog_Engine;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Financial_Engine;
using MJERPBusinessLayer.Inventory_Engine;
using MJERPBusinessLayer.Purchase_Engine;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Returns_Engins.PurchaseReturns_Engin
{
    public class PurchaseReturnsService
    {
        public static List<PurchaseReturnItemDTO> GetInvoiceItemsForReturn(int purchaseInvoiceId, int warehouseId)
        {
            return PurchaseReturnItemsDAL.GetInvoiceItemsForReturn(purchaseInvoiceId, warehouseId);
        }
        public List<PurchaseReturn> GetReturnsByInvoiceID(int purchaseInvoiceID)
        {
            return PurchaseReturnsDAL.GetReturnsByInvoiceID(purchaseInvoiceID);
        }

        public static PurchaseReturn GetPurchaseReturnByID(int purchaseReturnID)
        {
            return PurchaseReturnsDAL.GetPurchaseReturnByID(purchaseReturnID);
        }

        public List<PurchaseReturnItem> GetItems(int purchaseReturnID)
        {
            return PurchaseReturnItemsDAL.GetItemsByPurchaseReturnID(purchaseReturnID);
        }


        public OperationResult CreatePurchaseReturn(PurchaseReturn purchaseReturn)
        {
            if (purchaseReturn == null)
                return OperationResult.Fail("لا توجد بيانات");

            var invoice = PurchaseInvoicesService.GetPurchaseInvoiceByID(purchaseReturn.PurchaseInvoiceID);
            if (invoice == null)
                return OperationResult.Fail("لا توجد فاتورة شراء بهذا الرقم");

            if (UsersService.GetUserById(purchaseReturn.CreatedByUserID) == null)
                return OperationResult.Fail("معرف المستخدم غير صالح");

            if (purchaseReturn.Items == null || purchaseReturn.Items.Count == 0)
                return OperationResult.Fail("لا توجد عناصر للإرجاع");

            decimal totalAmount = 0;

            foreach (var item in purchaseReturn.Items)
            {
                if (item.Quantity <= 0)
                    return OperationResult.Fail("يجب أن تكون الكمية أكبر من 0");

                var invoiceItem = PurchaseInvoicesService.GetItemByPurchaseInvoiceItemID(item.PurchaseInvoiceItemID);
                if (invoiceItem == null)
                    return OperationResult.Fail("العنصر غير موجود في فاتورة الشراء");

                decimal returnedQty = PurchaseReturnItemsDAL.GetTotalReturnedQuantity(item.PurchaseInvoiceItemID);
                decimal remainingQty = invoiceItem.Quantity - returnedQty;

                if (item.Quantity > remainingQty)
                    return OperationResult.Fail($"الكمية المرتجعة ({item.Quantity}) أكبر من المتبقي في الفاتورة ({remainingQty})");

                decimal priceForOne = invoiceItem.Quantity == 0 ? 0 : invoiceItem.TotalPrice / invoiceItem.Quantity;
                item.UnitPrice = priceForOne;
                item.TotalPrice = priceForOne * item.Quantity;
                totalAmount += item.TotalPrice;
            }

            // حساب التسوية المالية: خصم من الدين أولاً، وما زاد يُسترد نقداً للصندوق
            decimal debtReduction = Math.Min(invoice.RemainingAmount, totalAmount);
            decimal cashRefundAmount = totalAmount - debtReduction;

            if (cashRefundAmount > 0)
            {
                if (purchaseReturn.CashBoxID <= 0 || CashBoxesService.GetCashBoxByID(purchaseReturn.CashBoxID) == null)
                    return OperationResult.Fail("يرجى تحديد صندوق صالح لاستلام المبلغ المسترد من المورد");
            }

            purchaseReturn.ReturnDate = DateTime.Now;
            purchaseReturn.TotalReturnAmount = totalAmount;

            // ================= TRANSACTION =================
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 1️⃣ إنشاء رأس المرتجع
                    int returnID = PurchaseReturnsDAL.Insert(purchaseReturn, connection, transaction);
                    if (returnID <= 0)
                        throw new Exception("فشل إنشاء مستند مرتجع المشتريات");

                    StockMovementsService movementService = new StockMovementsService();
                    StockService stockService = new StockService();
                    FinancialTransactionsService financialService = new FinancialTransactionsService();

                    // 2️⃣ إدخال تفاصيل المرتجع وإخراج البضاعة من المخزن (MovementTypeID = 6)
                    foreach (var item in purchaseReturn.Items)
                    {
                        item.PurchaseReturnID = returnID;

                        int itemID = PurchaseReturnItemsDAL.Insert(item, connection, transaction);
                        if (itemID <= 0)
                            throw new Exception("فشل إدخال عنصر المرتجع");

                        item.PurchaseReturnItemID = itemID;

                        StockMovement movement = new StockMovement
                        {
                            VariantID = item.VariantID,
                            WarehouseID = invoice.WarehouseID,
                            MovementTypeID = 6, // ReturnToSupplier
                            Quantity = item.Quantity,
                            ReferenceID = returnID,
                            ReferenceTypeID = 6, // PurchaseReturn
                            UnitID = item.UnitID,
                            CreatedDate = DateTime.Now,
                            CreatedByUserID = purchaseReturn.CreatedByUserID,
                            Notes = string.IsNullOrWhiteSpace(purchaseReturn.Notes) ? $"مرتجع شراء #{returnID}" : purchaseReturn.Notes
                        };

                        var moveResult = movementService.CreateMovement(movement, connection, transaction);
                        if (!moveResult.Success)
                            throw new Exception(moveResult.Message);

                        var stockResult = stockService.ApplyMovement(movement, connection, transaction);
                        if (!stockResult.Success)
                            throw new Exception(stockResult.Message);
                    }

                    // 3️⃣ تحديث ذمة فاتورة الشراء (تخفيض الدين وتعديل المدفوع الفعلي)
                    if (debtReduction > 0 || cashRefundAmount > 0)
                    {
                        invoice.RemainingAmount -= debtReduction;
                        invoice.PaidAmount = Math.Max(0, invoice.PaidAmount - cashRefundAmount);

                        bool invoiceUpdated = PurchaseInvoicesDAL.UpdatePayment(invoice, connection, transaction);
                        if (!invoiceUpdated)
                            throw new Exception("فشل تحديث رصيد فاتورة الشراء بعد الإرجاع");
                    }

                    // 4️⃣ تسجيل الحركة المالية في الصندوق فقط للمبلغ المسترد نقداً
                    if (cashRefundAmount > 0)
                    {
                        FinancialTransaction financial = new FinancialTransaction
                        {
                            TransactionDate = DateTime.Now,
                            Amount = cashRefundAmount,
                            ReferenceID = returnID,
                            ReferenceTypeID = 6, // PurchaseReturn
                            CreatedByUserID = purchaseReturn.CreatedByUserID,
                            FinancialTransactionTypeID = 9, // PurchaseReturn
                            Notes = $"مرتجع مشتريات لفاتورة #{invoice.InvoiceNumber}",
                            CashBoxID = purchaseReturn.CashBoxID
                        };

                        var finResult = financialService.CreateFinancialTransaction(financial, connection, transaction);
                        if (!finResult.Success)
                            throw new Exception(finResult.Message);
                    }

                    // 5️⃣ سجل التدقيق Audit
                    AuditLogService auditService = new AuditLogService();
                    AuditLog log = new AuditLog
                    {
                        TableName = "PurchaseReturns",
                        RecordID = returnID,
                        ActionType = "Insert",
                        OldValue = null,
                        NewValue = $"إرجاع شراء للفاتورة #{invoice.InvoiceNumber} بقيمة {totalAmount:N0} (خصم دين: {debtReduction:N0} | مسترد نقدي: {cashRefundAmount:N0})",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = purchaseReturn.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);
                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();
                    return OperationResult.Ok("تمت عملية إرجاع المشتريات وتسوية الحساب بنجاح ✅");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail("فشل تنفيذ المرتجع: " + ex.Message);
                }
            }
        }
        }
}
