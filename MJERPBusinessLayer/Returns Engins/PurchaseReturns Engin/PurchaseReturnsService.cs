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
            // ================= VALIDATION =================

            if (purchaseReturn == null)
                return OperationResult.Fail("لا يوجد بيانات");

            var invoice = PurchaseInvoicesService.GetPurchaseInvoiceByID(purchaseReturn.PurchaseInvoiceID);
            if (invoice == null)
                return OperationResult.Fail("لا توجد هذه الفاتورة");

            if (UsersService.GetUserById(purchaseReturn.CreatedByUserID) == null)
                return OperationResult.Fail("معرف المستخدم غير صالح");

            if (purchaseReturn.Items == null || purchaseReturn.Items.Count == 0)
                return OperationResult.Fail("لا يوجد عناصر");
            if (purchaseReturn.CashBoxID != 0)
            {
                if (CashBoxesService.GetCashBoxByID(purchaseReturn.CashBoxID) == null)
                    return OperationResult.Fail("الصندوق غير موجود");
            }

            decimal totalAmount = 0;

            foreach (var item in purchaseReturn.Items)
            {
                if (item.Quantity <= 0)
                    return OperationResult.Fail("يجب ان تكون الكمية اكبر من 0");

                var invoiceItem = PurchaseInvoicesService.GetItemByPurchaseInvoiceItemID(item.PurchaseInvoiceItemID);

                if (invoiceItem == null)
                    return OperationResult.Fail("العنصر غير موجود في فاتورة الشراء");
              
                decimal returnedQty = PurchaseReturnItemsDAL
                                         .GetTotalReturnedQuantity(item.PurchaseInvoiceItemID);

                decimal remainingQty = invoiceItem.Quantity - returnedQty;

                if (item.Quantity > remainingQty)
                    return OperationResult.Fail("الكمية المرجعة اكبر من المتبقي");


                decimal priceForOne = invoiceItem.Quantity == 0
                    ? 0
                    : invoiceItem.TotalPrice / invoiceItem.Quantity;
                totalAmount += priceForOne * item.Quantity;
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
                    // ===== 1. Insert Header =====
                    int returnID = PurchaseReturnsDAL.Insert(purchaseReturn, connection, transaction);
                    if (returnID <= 0)
                        throw new Exception("فشل إنشاء المرتجع");

                    // ===== Services =====
                    StockMovementsService movementService = new StockMovementsService();
                    StockService stockService = new StockService();
                    FinancialTransactionsService financialService = new FinancialTransactionsService();

                    // ===== 2. Insert Items + Stock OUT =====
                    foreach (var item in purchaseReturn.Items)
                    {
                        item.PurchaseReturnID = returnID;

                        int itemID = PurchaseReturnItemsDAL.Insert(item, connection, transaction);
                        if (itemID <= 0)
                            throw new Exception("فشل إدخال عنصر");

                        item.PurchaseReturnItemID = itemID;

                        // ===== Stock OUT =====
                        StockMovement movement = new StockMovement
                        {
                            VariantID = item.VariantID,
                            WarehouseID = invoice.WarehouseID,
                            MovementTypeID = 6, // Return to supplier
                            Quantity = item.Quantity,
                            ReferenceID = itemID,
                            ReferenceTypeID = 6,
                            UnitID =
        item.UnitID,
                            CreatedDate = DateTime.Now,
                            CreatedByUserID = purchaseReturn.CreatedByUserID,
                            Notes = purchaseReturn.Notes
                        };

                        var moveResult = movementService.CreateMovement(movement, connection, transaction);
                        if (!moveResult.Success)
                            throw new Exception(moveResult.Message);

                        var stockResult = stockService.ApplyMovement(movement, connection, transaction);
                        if (!stockResult.Success)
                            throw new Exception(stockResult.Message);
                    }

                    // ===== 3. Financial =====
                    FinancialTransaction financial = new FinancialTransaction
                    {
                        TransactionDate = DateTime.Now,
                        Amount = purchaseReturn.TotalReturnAmount,
                        ReferenceID = returnID,
                        ReferenceTypeID = 6,
                        CreatedByUserID = purchaseReturn.CreatedByUserID,
                        FinancialTransactionTypeID = 9, // PurchaseReturn
                        Notes = $"Purchase Return for Invoice #{invoice.PurchaseInvoiceID}",
                        CashBoxID = purchaseReturn.CashBoxID
                    };

                    var finResult = financialService.CreateFinancialTransaction(financial, connection, transaction);
                    if (!finResult.Success)
                        throw new Exception(finResult.Message);
                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "PurchaseReturns",
                        RecordID = returnID,
                        ActionType = "Insert",
                        OldValue = null,
                        NewValue = $"إرجاع شراء للفاتورة #{invoice.PurchaseInvoiceID} بقيمة {purchaseReturn.TotalReturnAmount}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = purchaseReturn.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);
                    // ===== 4. Commit =====
                    transaction.Commit();

                    return OperationResult.Ok("تمت عملية إرجاع المشتريات بنجاح");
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
