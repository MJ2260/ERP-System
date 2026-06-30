using System;
using Entities;
using MJERPDataLayer;
using System.Data.SqlClient;
using Shared.DTOs;

namespace MJERPBusinessLayer.Inventory_Engine
{
    public class StockAdjustmentsService
    {
        public static AdjustmentItemDto
GetAdjustmentItemByBarcode(
    string barcode,
    int warehouseID)
        {
            return
                StockAdjustmentsDAL
                .GetAdjustmentItemByBarcode(
                    barcode,
                    warehouseID);
        }


        public OperationResult CreateAdjustment(StockAdjustment adjustment)
        {
            if (adjustment == null) return OperationResult.Fail("بيانات الجرد غير صالحة");

            if (adjustment.Items == null || adjustment.Items.Count == 0)
                return OperationResult.Fail("يجب إضافة أصناف للجرد");

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    adjustment.AdjustmentDate = DateTime.Now;

                    int adjustmentID = StockAdjustmentsDAL.Insert(adjustment, connection, transaction);

                    if (adjustmentID <= 0)
                        throw new Exception("فشل إنشاء الجرد");

                    StockMovementsService movementsService = new StockMovementsService();
                    StockService stockService = new StockService();

                    foreach (var item in adjustment.Items)
                    {
                        if (item.QuantityDifference == 0)
                            continue;

                        item.AdjustmentID = adjustmentID;

                        int itemID = StockAdjustmentItemsDAL.Insert(item, connection, transaction);

                        if (itemID <= 0)
                            throw new Exception("فشل حفظ عنصر الجرد");

                        StockMovement movement =
     new StockMovement
     {
         VariantID = item.VariantID,
         WarehouseID = adjustment.WarehouseID,

         MovementTypeID =
             item.QuantityDifference >= 0
             ? 7
             : 8,

         Quantity =
             Math.Abs(
                 item.QuantityDifference),

         ReferenceID = adjustmentID,
         UnitID = item.UnitID,
         ReferenceTypeID = 3,
         CreatedDate = DateTime.Now,
         CreatedByUserID =
             adjustment.CreatedByUserID
     };

                        if (adjustment.AffectStock)
                        {
                            var moveResult =
                                movementsService.CreateMovement(
                                    movement,
                                    connection,
                                    transaction);

                            if (!moveResult.Success)
                                throw new Exception(moveResult.Message);

                            var stockResult =
                                stockService.ApplyMovement(
                                    movement,
                                    connection,
                                    transaction);

                            if (!stockResult.Success)
                                throw new Exception(stockResult.Message);
                        }
                    }

                    transaction.Commit();

                    return OperationResult.Ok("تم تنفيذ الجرد بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    return OperationResult.Fail("فشل تنفيذ الجرد: " + ex.Message);
                }
            }
        }

        public OperationResult CreateAdjustment(
    StockAdjustment adjustment,
    SqlConnection connection,
    SqlTransaction transaction)
        {
            if (adjustment == null)
                return OperationResult.Fail("بيانات الجرد غير صالحة");

            if (adjustment.Items == null || adjustment.Items.Count == 0)
                return OperationResult.Fail("يجب إضافة أصناف للجرد");

            try
            {
                adjustment.AdjustmentDate = DateTime.Now;

                int adjustmentID = StockAdjustmentsDAL.Insert(adjustment, connection, transaction);

                if (adjustmentID <= 0)
                    throw new Exception("فشل إنشاء الجرد");

                StockMovementsService movementsService = new StockMovementsService();
                StockService stockService = new StockService();

                foreach (var item in adjustment.Items)
                {
                    if (item.QuantityDifference == 0)
                        continue;

                    item.AdjustmentID = adjustmentID;

                    int itemID = StockAdjustmentItemsDAL.Insert(item, connection, transaction);

                    if (itemID <= 0)
                        throw new Exception("فشل حفظ عنصر الجرد");

                    StockMovement movement = new StockMovement
                    {
                        VariantID = item.VariantID,

                        WarehouseID =
        adjustment.WarehouseID,

                        MovementTypeID =
        item.QuantityDifference >= 0
        ? 7   // AdjustmentIncrease
        : 8,  // AdjustmentDecrease

                        Quantity =
        Math.Abs(
            item.QuantityDifference),

                        ReferenceID =
        adjustmentID,

                        ReferenceTypeID = 3,

                        UnitID =
        item.UnitID,

                        CreatedDate =
        DateTime.Now,

                        CreatedByUserID =
        adjustment.CreatedByUserID
                    };

                    if (adjustment.AffectStock)
                    {
                        var moveResult =
                            movementsService.CreateMovement(
                                movement,
                                connection,
                                transaction);

                        if (!moveResult.Success)
                            throw new Exception(moveResult.Message);

                        var stockResult =
                            stockService.ApplyMovement(
                                movement,
                                connection,
                                transaction);

                        if (!stockResult.Success)
                            throw new Exception(stockResult.Message);
                    }

                }

                return OperationResult.Ok("تم تنفيذ الجرد بنجاح");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail("فشل تنفيذ الجرد: " + ex.Message);
            }
        }


    }
}