using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Product_Engine;
using MJERPDataLayer;


namespace MJERPBusinessLayer.Inventory_Engine
{
    public class StockMovementsService
    {
       
            public static List<StockMovement> GetMovementsByVariant(int variantId)
            {
                return StockMovementsDAL.GetMovementsByVariant(variantId);
            }

            public static List<StockMovement> GetMovementsByWarehouse(int warehouseId)
            {
                return StockMovementsDAL.GetMovementsByWarehouse(warehouseId);
            }

            public static StockMovement GetMovement(int movementId)
            {
                return StockMovementsDAL.GetMovement(movementId);
            }

            public static StockMovement GetMovementDetails(int movementId)
            {
                StockMovement movement = StockMovementsDAL.GetMovement(movementId);

                if (movement == null)
                    return null;

                movement.ProductVariantInfo = ProductVariantsService.GetVariantByID(movement.VariantID);
                movement.WarehouseInfo = WarehousesService.GetWarehouseByID(movement.WarehouseID);
                movement.MovementTypeInfo = MovementTypesService.GetMovementTypeByID(movement.MovementTypeID);
                movement.UserInfo = UsersService.GetUserById(movement.CreatedByUserID);
                movement.ReferenceTypeInfo = ReferenceTypesService.GetReferenceTypeByID(movement.ReferenceTypeID.Value);

                return movement;
            }

        public static List<MovementViewDto>
GetMovementsViewByWarehouse(int warehouseId)
        {
            if (warehouseId <= 0)
                return new List<MovementViewDto>();

            return StockMovementsDAL
                .GetMovementsViewByWarehouse(
                    warehouseId
                );
        }
        public OperationResult CreateMovement(StockMovement movement, SqlConnection connection, SqlTransaction transaction)
        {
            // 1. التحقق من الحقول الإلزامية (التي لا تقبل Null)
            if (movement.VariantID <= 0)
                return OperationResult.Fail("رقم النسخة غير صالح");

            if (movement.WarehouseID <= 0)
                return OperationResult.Fail("رقم المخزن غير صالح");

            if (movement.MovementTypeID <= 0)
                return OperationResult.Fail("نوع الحركة غير صالح");

            if (movement.CreatedByUserID <= 0)
                return OperationResult.Fail("رقم المستخدم غير صالح");

            if (movement.Quantity <= 0)
                return OperationResult.Fail("الكمية يجب أن تكون أكبر من صفر");

            // 2. التحقق من الحقول الاختيارية (Nullable) - نشيك فقط إذا كان لها قيمة
            if (movement.ReferenceTypeID.HasValue && movement.ReferenceTypeID.Value <= 0)
                return OperationResult.Fail("نوع المرجع غير صالح");

            if (movement.ReferenceID.HasValue && movement.ReferenceID.Value <= 0)
                return OperationResult.Fail("رقم المرجع غير صالح");


            // 3. التحقق من وجود البيانات في قاعدة البيانات
            if (ProductVariantsDAL.GetVariantByID(movement.VariantID, connection, transaction) == null)
            {
                return OperationResult.Fail("النسخة غير موجودة");
            }

            if (WarehousesDAL.GetWarehouseByID(movement.WarehouseID) == null)
                return OperationResult.Fail("المخزن غير موجود");

            if (MovementTypesDAL.GetMovementTypeByID(movement.MovementTypeID) == null)
                return OperationResult.Fail("نوع الحركة غير موجود");

            // نشيك بالـ DB فقط إذا كان الـ ReferenceTypeID جاي بيه قيمة مو null
            if (movement.ReferenceTypeID.HasValue)
            {
                if (ReferenceTypesDAL.GetReferenceTypeByID(movement.ReferenceTypeID.Value) == null)
                    return OperationResult.Fail("نوع المرجع غير موجود في قاعدة البيانات");
            }

            if (!UsersDAL.UserIDExists(movement.CreatedByUserID))
                return OperationResult.Fail("المستخدم غير موجود");


            // 4. تنفيذ عملية الإدخال
            movement.CreatedDate = DateTime.Now;

            int newId = StockMovementsDAL.Insert(movement, connection, transaction);

            if (newId <= 0)
                return OperationResult.Fail("فشل في تسجيل حركة المخزون");

            movement.MovementID = newId;

            return OperationResult.Ok("تم تسجيل حركة المخزون بنجاح");
        }

    }
}
