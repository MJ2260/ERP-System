using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Product_Engine
{
    public class UnitConversionsService
    {
        public static List<UnitConversion> GetConversionsByProductID(int productID)
        {
            return UnitConversionsDAL.GetConversionsByProductID(productID);
        }
        public static decimal GetConversionFactor(int productID, int unitID)
        {
            return UnitConversionsDAL.GetConversionFactor(productID, unitID);
        }
        public static OperationResult CreateConversion(UnitConversion conversion)
        {
            if (conversion == null)
                return OperationResult.Fail("بيانات التحويل غير صالحة");

            if (conversion.ConversionFactor <= 0)
                return OperationResult.Fail("معامل التحويل يجب أن يكون أكبر من صفر");

            if (!ProductsDAL.ProductIDExists(conversion.ProductID))
                return OperationResult.Fail("المنتج غير موجود");

            if (!UnitsDAL.UnitIDExists(conversion.UnitID))
                return OperationResult.Fail("الوحدة غير موجودة");

            if (!UsersDAL.UserIDExists(conversion.CreatedByUserID))
                return OperationResult.Fail("المستخدم غير موجود");

            if (UnitConversionsDAL.ConversionExists(conversion.ProductID, conversion.UnitID))
                return OperationResult.Fail("هذا التحويل موجود مسبقاً");

            conversion.IsActive = true;
            conversion.CreatedDate = DateTime.Now;

            int id = UnitConversionsDAL.Insert(conversion);

            if (id <= 0)
                return OperationResult.Fail("فشل في إضافة التحويل");

            conversion.ConversionID = id;

            return OperationResult.Ok("تمت إضافة التحويل بنجاح");
        }
        public static OperationResult UpdateConversion(UnitConversion conversion)
        {
            if (conversion == null)
                return OperationResult.Fail("بيانات التحويل غير صالحة");

            if (conversion.ConversionID <= 0)
                return OperationResult.Fail("معرف التحويل غير صالح");

            if (conversion.ConversionFactor <= 0)
                return OperationResult.Fail("معامل التحويل يجب أن يكون أكبر من صفر");

            if (!UnitsDAL.UnitIDExists(conversion.UnitID))
                return OperationResult.Fail("الوحدة غير موجودة");

            bool updated = UnitConversionsDAL.Update(conversion);

            if (!updated)
                return OperationResult.Fail("فشل في تحديث التحويل");

            return OperationResult.Ok("تم تحديث التحويل بنجاح");
        }
        public static OperationResult ActivateConversion(int conversionID)
        {
            if (conversionID <= 0)
                return OperationResult.Fail("معرف التحويل غير صالح");

            bool activated = UnitConversionsDAL.SetConversionActiveStatus(conversionID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل التحويل");

            return OperationResult.Ok("تم تفعيل التحويل");
        }
        public static OperationResult DeactivateConversion(int conversionID)
        {
            if (conversionID <= 0)
                return OperationResult.Fail("معرف التحويل غير صالح");

            bool deactivated = UnitConversionsDAL.SetConversionActiveStatus(conversionID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل التحويل");

            return OperationResult.Ok("تم تعطيل التحويل");
        }

    }
}
