using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;
using MJERPDataLayer;


namespace MJERPBusinessLayer.Inventory_Engine
{
    public class StockTransfersService
    {
        public List<StockTransfer> GetAllTransfers()
        {
            return stockTransfersDAL.GetAllTransfers();
        }

        public StockTransfer GetTransferByID(int transferID)
        {
            return stockTransfersDAL.GetTransferByID(transferID);
        }

        public List<StockTransferItem> GetTransferItems(int transferID)
        {
            return StockTransfersItemsDAL.GetItemsByTransferID(transferID);
        }
        public OperationResult CreateTransfer(StockTransfer transfer)
        {
            if (transfer == null)
                return OperationResult.Fail("بيانات التحويل غير صالحة");

            if (transfer.FromWarehouseID <= 0 || transfer.ToWarehouseID <= 0)
                return OperationResult.Fail("المخزن غير صالح");

            if (transfer.FromWarehouseID == transfer.ToWarehouseID)
                return OperationResult.Fail("لا يمكن أن يكون المخزن المصدر والهدف نفس المخزن");

            if (transfer.Items == null || transfer.Items.Count == 0)
                return OperationResult.Fail("يجب إضافة أصناف للتحويل");

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 1️⃣ إدخال التحويل
                    int transferID = stockTransfersDAL.Insert(transfer, connection, transaction);

                    if (transferID <= 0)
                        throw new Exception("فشل إنشاء التحويل");

                    StockService stockService = new StockService();
                    StockMovementsService movementsService = new StockMovementsService();

                    foreach (var item in transfer.Items)
                    {
                        if (item.Quantity <= 0)
                            throw new Exception("الكمية يجب أن تكون أكبر من صفر");

                        if (item.VariantID <= 0)
                            throw new Exception("الصنف غير صالح");

                        item.TransferID = transferID;

                        // 2️⃣ إدخال عنصر التحويل
                        int itemID = StockTransfersItemsDAL.Insert(item, connection, transaction);

                        if (itemID <= 0)
                            throw new Exception("فشل حفظ عنصر التحويل");

                        // 3️⃣ حركة خروج من المخزن المصدر
                        StockMovement movementOut = new StockMovement
                        {
                            UnitID = item.UnitId,
                            VariantID = item.VariantID,
                            WarehouseID = transfer.FromWarehouseID,
                            MovementTypeID = 3, // TransferOut
                            Quantity = item.Quantity,
                            ReferenceID = transferID,
                            ReferenceTypeID = 2,
                            CreatedDate = DateTime.Now,
                            CreatedByUserID = transfer.CreatedByUserID
                        };

                        var moveOutResult = movementsService.CreateMovement(
                            movementOut,
                            connection,
                            transaction);

                        if (!moveOutResult.Success)
                            throw new Exception(moveOutResult.Message);

                        var resultOut = stockService.ApplyMovement(
                            movementOut,
                            connection,
                            transaction);

                        if (!resultOut.Success)
                            throw new Exception(resultOut.Message);


                        // 4️⃣ حركة دخول إلى المخزن الهدف
                        StockMovement movementIn = new StockMovement
                        {
                            UnitID = item.UnitId,

                            VariantID = item.VariantID,
                            WarehouseID = transfer.ToWarehouseID,
                            MovementTypeID = 4, // TransferIn
                            Quantity = item.Quantity,
                            ReferenceID = transferID,
                            ReferenceTypeID = 2,
                            CreatedDate = DateTime.Now,
                            CreatedByUserID = transfer.CreatedByUserID
                        };

                        var moveInResult = movementsService.CreateMovement(
                            movementIn,
                            connection,
                            transaction);

                        if (!moveInResult.Success)
                            throw new Exception(moveInResult.Message);

                        var resultIn = stockService.ApplyMovement(
                            movementIn,
                            connection,
                            transaction);

                        if (!resultIn.Success)
                            throw new Exception(resultIn.Message);
                    }

                    transaction.Commit();

                    return OperationResult.Ok("تم تنفيذ التحويل بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    return OperationResult.Fail("فشل تنفيذ التحويل: " + ex.Message);
                }
            }
        }
    } 
}
