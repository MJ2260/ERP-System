using System;
using System.Collections.Generic;
using Entities;
using MJERPDataLayer;


namespace MJERPBusinessLayer.Inventory_Engine
{
    public class MovementTypesService
    {
       
            public static List<MovementType> GetAllMovementTypes()
            {
                return MovementTypesDAL.GetAllMovementTypes();
            }

            public static MovementType GetMovementTypeByID(int id)
            {
                return MovementTypesDAL.GetMovementTypeByID(id);
            }

            public static MovementType GetMovementTypeByName(string name)
            {
                return MovementTypesDAL.GetMovementTypeByName(name);
            }


            public OperationResult CreateMovementType(MovementType movementType)
            {
                if (string.IsNullOrWhiteSpace(movementType.TypeName))
                    return OperationResult.Fail("اسم نوع الحركة مطلوب");

                if (movementType.AffectDirection != 1 && movementType.AffectDirection != -1)
                    return OperationResult.Fail("اتجاه التأثير يجب أن يكون 1 أو -1");

                var existing = MovementTypesDAL.GetMovementTypeByName(movementType.TypeName);

                if (existing != null)
                    return OperationResult.Fail("اسم نوع الحركة موجود مسبقاً");

                movementType.IsActive = true;

                int newID = MovementTypesDAL.Insert(movementType);

                if (newID <= 0)
                    return OperationResult.Fail("فشل في إنشاء نوع الحركة");

                movementType.MovementTypeID = newID;

                return OperationResult.Ok("تم إنشاء نوع الحركة بنجاح");
            }


            public OperationResult UpdateMovementType(MovementType movementType)
            {
                if (movementType.MovementTypeID <= 0)
                    return OperationResult.Fail("معرف نوع الحركة غير صالح");

                if (string.IsNullOrWhiteSpace(movementType.TypeName))
                    return OperationResult.Fail("اسم نوع الحركة مطلوب");

                if (movementType.AffectDirection != 1 && movementType.AffectDirection != -1)
                    return OperationResult.Fail("اتجاه التأثير يجب أن يكون 1 أو -1");

                var existing = MovementTypesDAL.GetMovementTypeByName(movementType.TypeName);

                if (existing != null && existing.MovementTypeID != movementType.MovementTypeID)
                    return OperationResult.Fail("اسم نوع الحركة مستخدم مسبقاً");

                bool updated = MovementTypesDAL.Update(movementType);

                if (!updated)
                    return OperationResult.Fail("حدث خطأ أثناء التحديث");

                return OperationResult.Ok("تم تحديث نوع الحركة بنجاح");
            }


            public OperationResult ActivateMovementType(int movementTypeID)
            {
                if (movementTypeID <= 0)
                    return OperationResult.Fail("معرف نوع الحركة غير صالح");

                bool activated = MovementTypesDAL.SetMovementTypeActiveStatus(movementTypeID, true);

                if (!activated)
                    return OperationResult.Fail("فشل في تفعيل نوع الحركة");

                return OperationResult.Ok("تم تفعيل نوع الحركة بنجاح");
            }


            public OperationResult DeactivateMovementType(int movementTypeID)
            {
                if (movementTypeID <= 0)
                    return OperationResult.Fail("معرف نوع الحركة غير صالح");

                bool deactivated = MovementTypesDAL.SetMovementTypeActiveStatus(movementTypeID, false);

                if (!deactivated)
                    return OperationResult.Fail("فشل في تعطيل نوع الحركة");

                return OperationResult.Ok("تم تعطيل نوع الحركة بنجاح");
            }
        
    }
}
