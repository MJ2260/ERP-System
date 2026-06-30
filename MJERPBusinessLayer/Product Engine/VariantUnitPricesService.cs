using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Product_Engine
{
    public class VariantUnitPricesService
    {
        public static List<VariantUnitPrice> GetPricesByVariantID(int variantID)
        {
            return VariantUnitPricesDAL.GetPricesByVariantID(variantID);
        }
        public static VariantUnitPrice GetPrice(int variantID, int unitID)
        {
            return VariantUnitPricesDAL.GetPrice(variantID, unitID);


        }

        public OperationResult UpdatePriceIfChanged(
    int variantId,
    int unitId,
    decimal newPurchasePrice,
    decimal newSalePrice,
    int userId,
    SqlConnection conn,
    SqlTransaction tran)
        {
            // 🔥 1. جيب السعر الحالي
            var current = VariantUnitPricesDAL.GetDefaultPrice(variantId, unitId, conn, tran);

            // 🟢 2. إذا ماكو سعر
            if (current == null)
            {
                VariantUnitPrice newPrice = new VariantUnitPrice
                {
                    VariantID = variantId,
                    UnitID = unitId,
                    PurchasePrice = newPurchasePrice,
                    SalePrice = newSalePrice,
                    IsDefault = true,
                    CreatedByUserID = userId
                };

                int id = VariantUnitPricesDAL.Insert(newPrice, conn, tran);

                if (id <= 0)
                    return OperationResult.Fail("فشل إضافة السعر");

                return OperationResult.Ok();
            }

            // 🟡 3. إذا نفس السعر → لا تسوي شي
            if (current.PurchasePrice == newPurchasePrice &&
                current.SalePrice == newSalePrice)
            {
                return OperationResult.Ok();
            }

            // 🔴 4. إذا السعر تغير

            // أول شي عطّل القديم
            VariantUnitPricesDAL.DisableAllPrices(variantId, unitId, conn, tran);

            // بعدين أضف الجديد
            VariantUnitPrice price = new VariantUnitPrice
            {
                VariantID = variantId,
                UnitID = unitId,
                PurchasePrice = newPurchasePrice,
                SalePrice = newSalePrice,
                IsDefault = true,
                CreatedByUserID = userId
            };

            int newId = VariantUnitPricesDAL.Insert(price, conn, tran);

            if (newId <= 0)
                return OperationResult.Fail("فشل تحديث السعر");

            return OperationResult.Ok();
        }


        public OperationResult CreatePrice(VariantUnitPrice price)
        {
            if (price == null)
                return OperationResult.Fail("بيانات السعر غير صالحة");

            if (price.VariantID <= 0)
                return OperationResult.Fail("النسخة غير صالحة");

            if (price.UnitID <= 0)
                return OperationResult.Fail("الوحدة غير صالحة");

            if (price.SalePrice <= 0)
                return OperationResult.Fail("سعر البيع يجب أن يكون أكبر من صفر");

            if (price.PurchasePrice < 0)
                return OperationResult.Fail("سعر الشراء غير صالح");

            var variant = ProductVariantsDAL.GetVariantByID(price.VariantID);

            if (variant == null)
                return OperationResult.Fail("النسخة غير موجودة");

            if (!UnitsDAL.UnitIDExists(price.UnitID))
                return OperationResult.Fail("الوحدة غير موجودة");

            if (!UsersDAL.UserIDExists(price.CreatedByUserID))
                return OperationResult.Fail("المستخدم غير موجود");

            if (VariantUnitPricesDAL.PriceExists(price.VariantID, price.UnitID))
                return OperationResult.Fail("السعر موجود مسبقاً لهذه الوحدة");

            price.IsDefault = true;
            price.CreatedDate = DateTime.Now;

            int id = VariantUnitPricesDAL.Insert(price);

            if (id <= 0)
                return OperationResult.Fail("فشل في إضافة السعر");

            price.VariantUnitPriceID = id;

            return OperationResult.Ok("تمت إضافة السعر بنجاح");
        }
        public OperationResult UpdatePrice(VariantUnitPrice price)
        {
            if (price == null)
                return OperationResult.Fail("بيانات السعر غير صالحة");

            if (price.VariantUnitPriceID <= 0)
                return OperationResult.Fail("معرف السعر غير صالح");

            if (price.SalePrice <= 0)
                return OperationResult.Fail("سعر البيع يجب أن يكون أكبر من صفر");

            if (price.PurchasePrice < 0)
                return OperationResult.Fail("سعر الشراء غير صالح");

            bool updated = VariantUnitPricesDAL.Update(price);

            if (!updated)
                return OperationResult.Fail("فشل في تحديث السعر");

            return OperationResult.Ok("تم تحديث السعر بنجاح");
        }
        public OperationResult ActivatePrice(int priceID)
        {
            if (priceID <= 0)
                return OperationResult.Fail("معرف السعر غير صالح");

            bool activated = VariantUnitPricesDAL.SetPriceActiveStatus(priceID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل السعر");

            return OperationResult.Ok("تم تفعيل السعر");
        }
        public OperationResult DeactivatePrice(int priceID)
        {
            if (priceID <= 0)
                return OperationResult.Fail("معرف السعر غير صالح");

            bool deactivated = VariantUnitPricesDAL.SetPriceActiveStatus(priceID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل السعر");

            return OperationResult.Ok("تم تعطيل السعر");
        }

    }
}
