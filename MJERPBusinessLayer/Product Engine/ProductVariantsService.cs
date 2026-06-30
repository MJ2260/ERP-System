using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using Entities;
using MJERPBusinessLayer.AuditLog_Engine;
using MJERPBusinessLayer.Inventory_Engine;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Product_Engine
{
    public class ProductVariantsService
    {
        public static BarcodeScanResultDTO GetVariantDetailsByBarcode(string barcode)
        {
            return clsVariantDisassemblyDetailsDAL.GetDetailsByBarcode(barcode);
        }

        public static List<ProductVariant> GetVariantsByProductIdAndUnitID(int productID, int unitID)
        {
            return ProductVariantsDAL.GetVariantsByProductIdAndUnitID(productID,unitID);
        }
        public static List<VariantGridDto> GetVariants(string search)
        {
            return ProductVariantsDAL.GetVariants(search);
        }
        public static List<ProductVariant> GetVariantsByProductID(int productID)
        {
            return ProductVariantsDAL.GetVariantsByProductID(productID);
        }
        public static ProductVariant GetVariantByID(int id)
        {
            return ProductVariantsDAL.GetVariantByID(id);
        }

        public static ProductVariant GetVariantByIDin(int id)
        {
            return ProductVariantsDAL.GetVariantByIDin(id);
        }
        public OperationResult CreateVariant( ProductVariant  variant)
        {
            if (variant == null)
                return OperationResult.Fail("بيانات النسخة غير صالحة");

            variant.VariantName = variant.VariantName?.Trim();
            variant.SKU = string.IsNullOrWhiteSpace(variant.SKU) ? null : variant.SKU.Trim();

            if (string.IsNullOrWhiteSpace(variant.VariantName))
                return OperationResult.Fail("اسم النسخة مطلوب");

            if (!ProductsDAL.ProductIDExists(variant.ProductID))
                return OperationResult.Fail("المنتج غير موجود");

            if (!UsersDAL.UserIDExists(variant.CreatedByUserID))
                return OperationResult.Fail("المستخدم غير موجود");

            if (ProductVariantsDAL.VariantNameExistsByProduct(variant.VariantName, variant.ProductID))
                return OperationResult.Fail("اسم النسخة موجود");

            if (variant.SKU != null && ProductVariantsDAL.SKUExists(variant.SKU))
                return OperationResult.Fail("SKU مستخدم");

            variant.IsActive = true;
            variant.CreatedDate = DateTime.Now;

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    int id = ProductVariantsDAL.Insert(variant, connection, transaction);

                    if (id <= 0)
                        throw new Exception("فشل إضافة النسخة");

                    variant.VariantID = id;

                    // Audit
                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "ProductVariants",
                        RecordID = id,
                        ActionType = "Insert",
                        OldValue = null,
                        NewValue = $"إنشاء Variant: {variant.VariantName}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = variant.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                    return OperationResult.Ok("تمت إضافة النسخة بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail("فشل: " + ex.Message);
                }
            }
        }

        public OperationResult CreateVariant(
        ProductVariant variant,
        List<VariantBarcode> barcodes,
        bool addOpeningStock,
        DataGridView grid,
        int warehouseId)
        {
            if (variant == null)
                return OperationResult.Fail(
                    "بيانات النسخة غير صالحة");

            variant.VariantName =
                variant.VariantName?.Trim();

            variant.SKU =
                string.IsNullOrWhiteSpace(
                    variant.SKU)
                ? null
                : variant.SKU.Trim();

            if (string.IsNullOrWhiteSpace(
                variant.VariantName))
            {
                return OperationResult.Fail(
                    "اسم النسخة مطلوب");
            }

            if (!ProductsDAL
                .ProductIDExists(
                    variant.ProductID))
            {
                return OperationResult.Fail(
                    "المنتج غير موجود");
            }

            if (!UsersDAL
                .UserIDExists(
                    variant.CreatedByUserID))
            {
                return OperationResult.Fail(
                    "المستخدم غير موجود");
            }

            if (ProductVariantsDAL
                .VariantNameExistsByProduct(
                    variant.VariantName,
                    variant.ProductID))
            {
                return OperationResult.Fail(
                    "اسم النسخة موجود");
            }

            if (variant.SKU != null &&
                ProductVariantsDAL
                .SKUExists(
                    variant.SKU))
            {
                return OperationResult.Fail(
                    "SKU مستخدم");
            }

            variant.IsActive = true;
            variant.CreatedDate =
                DateTime.Now;

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings
                    .ConnectionString))
            {
                connection.Open();

                SqlTransaction transaction =
                    connection
                    .BeginTransaction();

                try
                {
                    // =====================
                    // Create Variant
                    // =====================

                    int id =
                        ProductVariantsDAL
                        .Insert(
                            variant,
                            connection,
                            transaction);

                    if (id <= 0)
                    {
                        throw new Exception(
                            "فشل إضافة النسخة");
                    }

                    variant.VariantID = id;

                    // =====================
                    // Insert Barcodes
                    // =====================

                    if (barcodes != null)
                    {
                        foreach (var bc
                            in barcodes)
                        {
                            bc.VariantID = id;

                            int barcodeId =
                                VariantBarcodesDAL
                                .Insert(
                                    bc,
                                    connection,
                                    transaction);

                            if (barcodeId <= 0)
                            {
                                throw new Exception(
                                    "فشل إضافة باركود");
                            }
                        }
                    }

                    // =====================
                    // Opening Stock
                    // =====================

                    if (addOpeningStock &&
                        grid != null)
                    {
                        VariantUnitPricesService
                            priceService =
                            new VariantUnitPricesService();

                        StockMovementsService
                            movementService =
                            new StockMovementsService();

                        StockService
                            stockService =
                            new StockService();

                        foreach (
                            DataGridViewRow row
                            in grid.Rows)
                        {
                            if (row.IsNewRow)
                                continue;

                            decimal quantity =
                                Convert.ToDecimal(
                                    row.Cells["Quantity"]
                                    .Value ?? 0);

                            decimal buyPrice =
                                Convert.ToDecimal(
                                    row.Cells["BuyPrice"]
                                    .Value ?? 0);

                            decimal sellPrice =
                                Convert.ToDecimal(
                                    row.Cells["SellPrice"]
                                    .Value ?? 0);

                            string barcode =
                                row.Cells["Barcode"]
                                .Value?.ToString();

                            if (string.IsNullOrWhiteSpace(
                                barcode))
                            {
                                continue;
                            }

                            // =====================
                            // Get Barcode Unit
                            // =====================

                            var barcodeObj =
                                barcodes
                                .FirstOrDefault(
                                    x =>
                                    x.Barcode ==
                                    barcode);

                            if (barcodeObj == null)
                                continue;

                            // =====================
                            // Add Price
                            // =====================

                            var priceResult =
                                priceService
                                .UpdatePriceIfChanged(

                                    id,

                                    barcodeObj
                                    .UnitID,

                                    buyPrice,

                                    sellPrice,

                                    variant
                                    .CreatedByUserID,

                                    connection,

                                    transaction);

                            if (!priceResult.Success)
                            {
                                throw new Exception(
                                    priceResult.Message);
                            }

                            // =====================
                            // Add Opening Stock
                            // =====================

                            if (quantity > 0)
                            {
                                StockMovement
                                    movement =
                                    new StockMovement
                                    {
                                        VariantID =
                                            id,

                                        WarehouseID =
                                            warehouseId,

                                        MovementTypeID =
                                            14,

                                        Quantity =
                                            quantity,

                                        UnitID =
                                            barcodeObj
                                            .UnitID,

                                        ReferenceID =null
                                            ,

                                        ReferenceTypeID = null
                                            ,

                                        CreatedDate =
                                            DateTime.Now,

                                        CreatedByUserID =
                                            variant
                                            .CreatedByUserID,

                                        Notes =
                                            "Opening Stock"
                                    };

                                var moveResult =
                                    movementService
                                    .CreateMovement(
                                        movement,
                                        connection,
                                        transaction);

                                if (!moveResult.Success)
                                {
                                    throw new Exception(
                                        moveResult
                                        .Message);
                                }

                                var stockResult =
                                    stockService
                                    .ApplyMovement(
                                        movement,
                                        connection,
                                        transaction);

                                if (!stockResult.Success)
                                {
                                    throw new Exception(
                                        stockResult
                                        .Message);
                                }
                            }
                        }
                    }

                    // =====================
                    // Audit
                    // =====================

                    AuditLogService
                        auditService =
                        new AuditLogService();

                    AuditLog log =
                        new AuditLog
                        {
                            TableName =
                                "ProductVariants",

                            RecordID = id,

                            ActionType =
                                "Insert",

                            OldValue = null,

                            NewValue =
                                $"إنشاء Variant: {variant.VariantName}",

                            ActionDate =
                                DateTime.Now,

                            PerformedByUserID =
                                variant
                                .CreatedByUserID
                        };

                    var auditResult =
                        auditService
                        .CreateAuditLog(
                            log,
                            connection,
                            transaction);

                    if (!auditResult.Success)
                    {
                        throw new Exception(
                            auditResult.Message);
                    }

                    transaction.Commit();

                    return OperationResult.Ok(
                        "تمت إضافة النسخة مع الباركودات بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    return OperationResult.Fail(
                        "فشل: " + ex.Message);
                }
            }
        }
        public OperationResult UpdateVariant(ProductVariant variant, List<VariantBarcode> barcodes)
        {
            if (variant == null)
                return OperationResult.Fail("بيانات غير صالحة");

            if (variant.VariantID <= 0)
                return OperationResult.Fail("ID غير صالح");

            var oldVariant = ProductVariantsDAL.GetVariantByID(variant.VariantID);

            if (oldVariant == null)
                return OperationResult.Fail("غير موجود");

            variant.VariantName = variant.VariantName?.Trim();
            variant.SKU = string.IsNullOrWhiteSpace(variant.SKU) ? null : variant.SKU.Trim();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 🟢 تحديث الفاريانت
                    bool updated = ProductVariantsDAL.Update(variant, connection, transaction);

                    if (!updated)
                        throw new Exception("فشل التحديث");

                    // 🔥 حذف الباركودات القديمة
                    VariantBarcodesDAL.DeleteByVariantID(variant.VariantID, connection, transaction);

                    // 🔥 إضافة الجديدة
                    if (barcodes != null)
                    {
                        foreach (var bc in barcodes)
                        {
                            bc.VariantID = variant.VariantID;

                            int id = VariantBarcodesDAL.Insert(bc, connection, transaction);

                            if (id <= 0)
                                throw new Exception("فشل إضافة باركود");
                        }
                    }

                    // 🔹 Audit
                    AuditLog log = new AuditLog
                    {
                        TableName = "ProductVariants",
                        RecordID = variant.VariantID,
                        ActionType = "Update",
                        OldValue = $"قديم: {oldVariant.VariantName}",
                        NewValue = $"جديد: {variant.VariantName}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = variant.CreatedByUserID
                    };

                    var auditService = new AuditLogService();
                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                    return OperationResult.Ok("تم التحديث مع الباركودات");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail(ex.Message);
                }
            }
        }
        public  OperationResult ActivateVariant(int variantID)
        {
            if (variantID <= 0)
                return OperationResult.Fail("معرف النسخة غير صالح");

            bool activated = ProductVariantsDAL.SetVariantActiveStatus(variantID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل النسخة");

            return OperationResult.Ok("تم تفعيل النسخة");
        }
        public  OperationResult DeactivateVariant(int variantID)
        {
            if (variantID <= 0)
                return OperationResult.Fail("معرف النسخة غير صالح");

            bool deactivated = ProductVariantsDAL.SetVariantActiveStatus(variantID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل النسخة");

            return OperationResult.Ok("تم تعطيل النسخة");
        }


    }
}
