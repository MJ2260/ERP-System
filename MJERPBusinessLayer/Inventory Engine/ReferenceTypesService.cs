using System;
using System.Collections.Generic;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Inventory_Engine
{
    public class ReferenceTypesService
    {
            public static List<ReferenceType> GetAllReferenceTypes()
            {
                return ReferenceTypesDAL.GetAllReferenceTypes();
            }

            public static ReferenceType GetReferenceTypeByID(int id)
            {
                return ReferenceTypesDAL.GetReferenceTypeByID(id);
            }

            public static ReferenceType GetReferenceTypeByName(string name)
            {
                return ReferenceTypesDAL.GetReferenceTypeByName(name);
            }


            public OperationResult CreateReferenceType(ReferenceType type)
            {
                if (string.IsNullOrWhiteSpace(type.TypeName))
                    return OperationResult.Fail("اسم نوع المرجع مطلوب");

                if (string.IsNullOrWhiteSpace(type.SourceTable))
                    return OperationResult.Fail("اسم الجدول المصدر مطلوب");

                var existing = ReferenceTypesDAL.GetReferenceTypeByName(type.TypeName);

                if (existing != null)
                    return OperationResult.Fail("اسم نوع المرجع موجود مسبقاً");

                type.IsActive = true;

                int newID = ReferenceTypesDAL.Insert(type);

                if (newID <= 0)
                    return OperationResult.Fail("فشل في إنشاء نوع المرجع");

                type.ReferenceTypeID = newID;

                return OperationResult.Ok("تم إنشاء نوع المرجع بنجاح");
            }


            public OperationResult UpdateReferenceType(ReferenceType type)
            {
                if (type.ReferenceTypeID <= 0)
                    return OperationResult.Fail("معرف نوع المرجع غير صالح");

                if (string.IsNullOrWhiteSpace(type.TypeName))
                    return OperationResult.Fail("اسم نوع المرجع مطلوب");

                if (string.IsNullOrWhiteSpace(type.SourceTable))
                    return OperationResult.Fail("اسم الجدول المصدر مطلوب");

                var existing = ReferenceTypesDAL.GetReferenceTypeByName(type.TypeName);

                if (existing != null && existing.ReferenceTypeID != type.ReferenceTypeID)
                    return OperationResult.Fail("اسم نوع المرجع مستخدم مسبقاً");

                bool updated = ReferenceTypesDAL.Update(type);

                if (!updated)
                    return OperationResult.Fail("حدث خطأ أثناء التحديث");

                return OperationResult.Ok("تم تحديث نوع المرجع بنجاح");
            }


            public OperationResult ActivateReferenceType(int referenceTypeID)
            {
                if (referenceTypeID <= 0)
                    return OperationResult.Fail("معرف نوع المرجع غير صالح");

                bool activated = ReferenceTypesDAL.SetReferenceTypeActiveStatus(referenceTypeID, true);

                if (!activated)
                    return OperationResult.Fail("فشل في تفعيل نوع المرجع");

                return OperationResult.Ok("تم تفعيل نوع المرجع بنجاح");
            }


            public OperationResult DeactivateReferenceType(int referenceTypeID)
            {
                if (referenceTypeID <= 0)
                    return OperationResult.Fail("معرف نوع المرجع غير صالح");

                bool deactivated = ReferenceTypesDAL.SetReferenceTypeActiveStatus(referenceTypeID, false);

                if (!deactivated)
                    return OperationResult.Fail("فشل في تعطيل نوع المرجع");

                return OperationResult.Ok("تم تعطيل نوع المرجع بنجاح");
            }
        
    }
}
