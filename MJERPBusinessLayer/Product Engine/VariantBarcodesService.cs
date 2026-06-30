using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using Shared.DTOs;
using MJERPDataLayer;
using System.Xml.Linq;

namespace MJERPBusinessLayer.Product_Engine
{
    public class VariantBarcodesService
    {
            public BarcodeResultDto GetItemByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return null;

            barcode = barcode.Trim();

            var result = VariantBarcodesDAL.GetByBarcodeBay(barcode);

            // 🔴 إذا ما موجود
            if (result == null)
                return null;

            // 🔥 تگدر تضيف منطق إضافي هنا
            return result;
        }
        

            // ================= GET BY VARIANT =================
            public  static List<VariantBarcode> GetBarcodesByVariant(int variantID)
            {
                if (variantID <= 0)
                    return new List<VariantBarcode>();

                return VariantBarcodesDAL.GetByVariantID(variantID);
            }

            // ================= GET BY BARCODE (Scanner) =================
            public VariantBarcode GetByBarcode(string barcode)
            {
                if (string.IsNullOrWhiteSpace(barcode))
                    return null;

                return VariantBarcodesDAL.GetByBarcode(barcode.Trim());
            }

        // ================= ADD BARCODE =================

        public OperationResult AddBarcode(VariantBarcode barcode)
        {
            if (barcode == null)
                return OperationResult.Fail("بيانات الباركود غير صالحة");

            if (barcode.VariantID <= 0)
                return OperationResult.Fail("Variant غير صالح");

            if (barcode.UnitID <= 0)
                return OperationResult.Fail("الوحدة غير صالحة");

            if (string.IsNullOrWhiteSpace(barcode.Barcode))
                return OperationResult.Fail("الباركود مطلوب");

            barcode.Barcode = barcode.Barcode.Trim();

            if (VariantBarcodesDAL.BarcodeExists(barcode.Barcode))
                return OperationResult.Fail("هذا الباركود مستخدم مسبقاً");

            if (VariantBarcodesDAL.VariantUnitExists(barcode.VariantID, barcode.UnitID))
                return OperationResult.Fail("هذه الوحدة مضافة مسبقاً لهذا المنتج");

            int id = VariantBarcodesDAL.Insert(barcode);

            if (id <= 0)
                return OperationResult.Fail("فشل في إضافة الباركود");

            return OperationResult.Ok("تمت إضافة الباركود بنجاح");
        }
        public OperationResult AddBarcode(VariantBarcode barcode, SqlConnection connection, SqlTransaction transaction)
            {
                if (barcode == null)
                    return OperationResult.Fail("بيانات الباركود غير صالحة");

                if (barcode.VariantID <= 0)
                    return OperationResult.Fail("Variant غير صالح");

                if (barcode.UnitID <= 0)
                    return OperationResult.Fail("الوحدة غير صالحة");

                if (string.IsNullOrWhiteSpace(barcode.Barcode))
                    return OperationResult.Fail("الباركود مطلوب");

                barcode.Barcode = barcode.Barcode.Trim();

                if (VariantBarcodesDAL.BarcodeExists(barcode.Barcode))
                    return OperationResult.Fail("الباركود مستخدم مسبقاً");

                int id = VariantBarcodesDAL.Insert(barcode, connection, transaction);

                if (id <= 0)
                    return OperationResult.Fail("فشل في إضافة الباركود");

                return OperationResult.Ok("تمت إضافة الباركود بنجاح");
            }

            // ================= DELETE BARCODE =================
            public OperationResult DeleteBarcode(int id, SqlConnection connection, SqlTransaction transaction)
            {
                if (id <= 0)
                    return OperationResult.Fail("المعرف غير صالح");

                bool deleted = VariantBarcodesDAL.Delete(id, connection, transaction);

                if (!deleted)
                    return OperationResult.Fail("فشل في حذف الباركود");

                return OperationResult.Ok("تم حذف الباركود");
            }


         public static OperationResult<VariantGridDto> GetVariantByBarcode(string Barcode)
        {
            int variantID = 0;
            int unitID = 0;
            decimal price = 0;
            string name = "";
            string unitName = "";
            bool result = VariantBarcodesDAL.GetByBarcode(
                Barcode,
                ref variantID,
                ref unitID,
                ref name,
                ref price,ref unitName);

            if (!result)
                return OperationResult<VariantGridDto>.Fail("لا يوجد");

            VariantGridDto dto = new VariantGridDto
            {
                VariantID = variantID,
                UnitID = unitID,
                Barcode = Barcode,
                Price = price,
                ProductVName = name,
                UnitName = unitName

            };

            return OperationResult<VariantGridDto>.Ok(dto, "تم العثور على المنتج");

        }
        public static OperationResult<VariantGridDto> GetVariantByName(string Name)
        {
            int variantID = 0;
            int unitID = 0;
            decimal price = 0;
            string barcode = "";

            bool result = VariantBarcodesDAL.GetByName(
                Name,
                ref variantID,
                ref unitID,
                ref price,
                ref barcode);

            if (!result)
                return OperationResult<VariantGridDto>.Fail("لا يوجد");

            VariantGridDto dto = new VariantGridDto
            {
                VariantID = variantID,
                UnitID = unitID,
                Barcode = barcode,
                Price = price,
                ProductVName = Name
            };

            return OperationResult<VariantGridDto>.Ok(dto, "تم العثور على المنتج");

        }
    }
    }


