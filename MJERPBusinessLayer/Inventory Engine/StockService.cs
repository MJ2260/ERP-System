using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;
using MJERPBusinessLayer.AuditLog_Engine;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Product_Engine;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Inventory_Engine
{
    public class StockService
    {
        public static Stock GetStock(
    int variantId,
    int unitId,
    int warehouseId)
        {
            return StockDAL
                .GetStock(
                    variantId,
                    unitId,
                    warehouseId);
        }

        public static List<Stock> GetStockByVariant(int variantId)
        {
            return StockDAL.GetStockByVariant(variantId);
        }

        public static List<Stock> GetStockByWarehouse(int warehouseId)
        {
            return StockDAL.GetStockByWarehouse(warehouseId);
        }

        public OperationResult ApplyMovement(StockMovement movement)
        {
            if (movement == null)
                return OperationResult.Fail("حدث خطأ أثناء معالجة حركة المخزون");

            if (movement.Quantity <= 0)
                return OperationResult.Fail("الكمية يجب أن تكون أكبر من صفر");

            if (ProductVariantsService.GetVariantByID(movement.VariantID) == null)
                return OperationResult.Fail("الصنف غير موجود");

            if (WarehousesService.GetWarehouseByID(movement.WarehouseID) == null)
                return OperationResult.Fail("المخزن غير موجود");

            MovementType movementType = MovementTypesService.GetMovementTypeByID(movement.MovementTypeID);

            if (movementType == null)
                return OperationResult.Fail("نوع الحركة غير موجود");

            Stock stock =
    StockDAL.GetStock(
        movement.VariantID,
        movement.UnitID.Value,
        movement.WarehouseID);

            decimal change = movement.Quantity * movementType.AffectDirection;

            if (stock == null)
            {
                if (change < 0)
                    return OperationResult.Fail("لا يمكن إنقاص المخزون لأن الصنف غير موجود في المخزن");

                Stock newStock = new Stock
                {
                    VariantID = movement.VariantID,
                    WarehouseID = movement.WarehouseID,
                    UnitID =
    movement.UnitID.Value,
                    Quantity = change
                };

                int id = StockDAL.Insert(newStock);

                if (id <= 0)
                    return OperationResult.Fail("فشل إنشاء سجل المخزون");

                return OperationResult.Ok("تم إنشاء المخزون بنجاح");
            }
            else
            {
                if (movementType.AffectDirection < 0 && stock.Quantity < movement.Quantity)
                    return OperationResult.Fail("المخزون غير كافٍ لإتمام العملية");

                stock.Quantity += change;

                if (!StockDAL.Update(stock))
                    return OperationResult.Fail("حدث خطأ أثناء تحديث المخزون");

                return OperationResult.Ok("تم تحديث المخزون بنجاح");
            }
        }
        public OperationResult ApplyMovement(StockMovement movement, SqlConnection connection, SqlTransaction transaction)
        {
            // 1. التحقق من أن الكائن ليس فارغاً
            if (movement == null)
                return OperationResult.Fail("حدث خطأ أثناء معالجة حركة المخزون");

            // 2. التحقق من الكمية
            if (movement.Quantity <= 0)
                return OperationResult.Fail("الكمية يجب أن تكون أكبر من صفر");

            // 3. التحقق من وحدة القياس (لأنها Nullable بالـ SQL والسي شارب)
            if (!movement.UnitID.HasValue || movement.UnitID.Value <= 0)
                return OperationResult.Fail("وحدة القياس مطلوبة لإتمام حركة المخزون");

            // 4. التحقق من وجود الصنف (باستخدام الـ Transaction المفتوحة لمنع تعليق البرنامج)
            if (ProductVariantsDAL.GetVariantByID(movement.VariantID, connection, transaction) == null)
                return OperationResult.Fail("الصنف غير موجود");

            // 5. التحقق من وجود المخزن
            if (WarehousesDAL.GetWarehouseByID(movement.WarehouseID) == null)
                return OperationResult.Fail("المخزن غير موجود");

            // 6. جلب نوع الحركة لمعرفة اتجاه التأثير (زيادة أم نقصان)
            MovementType movementType = MovementTypesDAL.GetMovementTypeByID(movement.MovementTypeID);

            if (movementType == null)
                return OperationResult.Fail("نوع الحركة غير موجود");

            // 7. جلب سجل المخزن الحالي بناءً على الصنف والوحدة والمخزن
            Stock stock = StockDAL.GetStock(
                movement.VariantID,
                movement.UnitID.Value, // مأمنين هنا لأن شيكنا فوق بالـ HasValue
                movement.WarehouseID,
                connection,
                transaction);

            // حساب كمية التغيير (الكمية * اتجاه التأثير 1 أو -1)
            decimal change = movement.Quantity * movementType.AffectDirection;

            // 8. إذا كان الصنف ليس له سجل سابق في هذا المخزن
            if (stock == null)
            {
                // إذا كانت العملية صادر (إنقاص) والمخزن صفر، نرفض العملية
                if (change < 0)
                    return OperationResult.Fail("لا يمكن إنقاص المخزون لأن الصنف غير موجود في المخزن");

                // إنشاء سجل مخزن جديد
                Stock newStock = new Stock
                {
                    VariantID = movement.VariantID,
                    WarehouseID = movement.WarehouseID,
                    UnitID = movement.UnitID.Value,
                    Quantity = change
                };

                int id = StockDAL.Insert(newStock, connection, transaction);

                if (id <= 0)
                    return OperationResult.Fail("فشل إنشاء سجل المخزون");

                return OperationResult.Ok("تم إنشاء المخزون بنجاح");
            }
            // 9. إذا كان السجل موجوداً مسبقاً، نقوم بتحديثه
            else
            {
                // التحقق من عدم السحب بالسالب (إذا كان المخزون الحالي لا يكفي)
                if (stock.Quantity + change < 0)
                    return OperationResult.Fail("المخزون غير كافٍ لإتمام العملية");

                stock.Quantity += change;

                // تحديث الكمية الجديدة في قاعدة البيانات
                if (!StockDAL.Update(stock, connection, transaction))
                    return OperationResult.Fail("حدث خطأ أثناء تحديث المخزون");

                return OperationResult.Ok("تم تحديث المخزون بنجاح");
            }
        }

        public OperationResult CreateDisassembly(int variantID, int fromUnitID, int toUnitID, decimal qty, decimal subItemsCount, int warehouseID, int userID, decimal? manualPurchasePrice = null, decimal? manualSalePrice = null)
        
            {
            if (variantID <= 0 || fromUnitID <= 0 || toUnitID <= 0)
                return OperationResult.Fail("بيانات الأصناف أو الوحدات غير صالحة");

            if (fromUnitID == toUnitID)
                return OperationResult.Fail("لا يمكن التفكيك إلى نفس الوحدة");

            if (qty <= 0)
                return OperationResult.Fail("الكمية المراد تفكيكها يجب أن تكون أكبر من صفر");

            if (subItemsCount <= 0)
                return OperationResult.Fail("سعة الوحدة (عدد القطع) يجب أن تكون أكبر من صفر");

            if (warehouseID <= 0)
                return OperationResult.Fail("المخزن المحدد غير صالح");

            // 2. فحص الأمان: هل متوفرة كمية كافية من الكواني/الصناديق قبل الكسر؟
            Stock bigUnitStock = StockDAL.GetStock(variantID, fromUnitID, warehouseID);
            if (bigUnitStock == null || bigUnitStock.Quantity < qty)
                return OperationResult.Fail("المخزون الحالي من الوحدة الكبيرة غير كافٍ لإتمام عملية التفكيك!");

            // حساب الكمية الصافية الناتجة للقطع الصغيرة
            decimal addedSmallQty = qty * subItemsCount;

            // 3. فتح اتصال مأمن بـ Transaction وحدة
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    StockMovementsService movementService = new StockMovementsService();

                    // الحركة (أ): خصم الوحدة الكبيرة - DisassemblyOut (12)
                    StockMovement outMovement = new StockMovement
                    {
                        VariantID = variantID,
                        UnitID = fromUnitID,
                        WarehouseID = warehouseID,
                        MovementTypeID = 12,
                        Quantity = qty,
                        ReferenceID = null,
                        ReferenceTypeID = 3,
                        CreatedByUserID = userID
                    };

                    var moveOutResult = movementService.CreateMovement(outMovement, connection, transaction);
                    if (!moveOutResult.Success) throw new Exception(moveOutResult.Message);

                    var stockOutResult = this.ApplyMovement(outMovement, connection, transaction);
                    if (!stockOutResult.Success) throw new Exception(stockOutResult.Message);

                    // الحركة (ب): إضافة الوحدة الصغيرة - DisassemblyIn (13)
                    StockMovement inMovement = new StockMovement
                    {
                        VariantID = variantID,
                        UnitID = toUnitID,
                        WarehouseID = warehouseID,
                        MovementTypeID = 13,
                        Quantity = addedSmallQty,
                        ReferenceID = null,
                        ReferenceTypeID = 3,
                        CreatedByUserID = userID
                    };

                    var moveInResult = movementService.CreateMovement(inMovement, connection, transaction);
                    if (!moveInResult.Success) throw new Exception(moveInResult.Message);

                    var stockInResult = this.ApplyMovement(inMovement, connection, transaction);
                    if (!stockInResult.Success) throw new Exception(stockInResult.Message);

                    // تحديث أسعار الوحدة الصغيرة إذا تم تمريرها
                    if (manualPurchasePrice.HasValue && manualSalePrice.HasValue)
                    {
                        VariantUnitPricesService service = new VariantUnitPricesService();
                        var result = service.UpdatePriceIfChanged(variantID, toUnitID, manualPurchasePrice.Value, manualSalePrice.Value, userID, connection, transaction);
                        if (!result.Success) throw new Exception(result.Message);
                    }

                    // الحركة (جـ): توثيق العملية بجدول الـ Audit Log
                    AuditLogService auditService = new AuditLogService();
                    AuditLog log = new AuditLog
                    {
                        TableName = "Stock",
                        RecordID = variantID,
                        ActionType = "Disassembly",
                        OldValue = null,
                        NewValue = $"تفكيك كمية {qty} من الوحدة {fromUnitID} وتحويلها بسعة {subItemsCount} إلى الوحدة {toUnitID}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = userID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);
                    if (!auditResult.Success) throw new Exception(auditResult.Message);

                    transaction.Commit();
                    return OperationResult.Ok("تمت عملية تفكيك المخزون وتحديث الرفوف بنجاح 🚀");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail("فشل تنفيذ عملية التفكيك: " + ex.Message);
                }
            }
        }

           
       
            
    }


}

