using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPBusinessLayer.AuditLog_Engine;
using MJERPBusinessLayer.Core;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Product_Engine
{
    public class ProductsService
    {
        public static List<ProductDTO> GetProducts(int? warehouseId)
        {
            return ProductsDAL.GetProducts(warehouseId);
        }
        public static List<Product> GetAllProducts()
        {
            return ProductsDAL.GetAllProducts();
        }

        public static List<Product> GetAllProductsByCategoryID(int CategoryID)
        {
            return ProductsDAL.GetAllProductsByCategoryID(CategoryID);
        }
        public Product GetProductByID(int id)
        {
            return ProductsDAL.GetProductByID(id);
        }


        public OperationResult CreateProduct(Product product)
        {
            if (product == null)
                return OperationResult.Fail("بيانات الصنف غير صالحة");

            if (string.IsNullOrWhiteSpace(product.ProductName))
                return OperationResult.Fail("اسم الصنف مطلوب");

            if (!CategoriesDAL.UnitCategoryIDExists(product.CategoryID))
                return OperationResult.Fail("التصنيف غير موجود");

            if (!UnitsDAL.UnitIDExists(product.BaseUnitID))
                return OperationResult.Fail("الوحدة غير موجودة");

            if (!UsersDAL.UserIDExists(product.CreatedByUserID))
                return OperationResult.Fail("المستخدم غير موجود");

            product.ProductName = product.ProductName.Trim();
            product.IsActive = true;
            product.CreatedDate = DateTime.Now;

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 1. Insert
                    int id = ProductsDAL.Insert(product, connection, transaction);

                    if (id <= 0)
                        throw new Exception("فشل في إضافة الصنف");

                    product.ProductID = id;

                    // 2. Audit
                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "Products",
                        RecordID = id,
                        ActionType = "Insert",
                        OldValue = null,
                        NewValue = $"تم إنشاء صنف: {product.ProductName}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = product.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                    return OperationResult.Ok("تمت إضافة الصنف بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail("فشل في إضافة الصنف: " + ex.Message);
                }
            }
        }
        public OperationResult UpdateProduct(Product product)
        {
            if (product.ProductID <= 0)
                return OperationResult.Fail("معرف الصنف غير صالح");

            var oldProduct = ProductsDAL.GetProductByID(product.ProductID);

            if (oldProduct == null)
                return OperationResult.Fail("الصنف غير موجود");

            product.ProductName = product.ProductName?.Trim();

            if (string.IsNullOrWhiteSpace(product.ProductName))
                return OperationResult.Fail("اسم الصنف مطلوب");

            if (!CategoriesDAL.UnitCategoryIDExists(product.CategoryID))
                return OperationResult.Fail("التصنيف غير موجود");

            if (!UnitsDAL.UnitIDExists(product.BaseUnitID))
                return OperationResult.Fail("الوحدة غير موجودة");

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    bool updated = ProductsDAL.Update(product, connection, transaction);

                    if (!updated)
                        throw new Exception("فشل في تحديث الصنف");

                    // Audit
                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "Products",
                        RecordID = product.ProductID,
                        ActionType = "Update",
                        OldValue = $"الاسم القديم: {oldProduct.ProductName}",
                        NewValue = $"الاسم الجديد: {product.ProductName}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = product.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                    return OperationResult.Ok("تم تحديث الصنف بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail("فشل في تحديث الصنف: " + ex.Message);
                }
            }
        }
        public OperationResult ActivateProduct(int productID)
        {
            if (productID <= 0)
                return OperationResult.Fail("معرف الصنف غير صالح");

            bool activated = ProductsDAL.SetProductActiveStatus(productID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل الصنف");

            return OperationResult.Ok("تم تفعيل الصنف");
        }

        public OperationResult DeactivateProduct(int productID)
        {
            if (productID <= 0)
                return OperationResult.Fail("معرف الصنف غير صالح");

            bool deactivated = ProductsDAL.SetProductActiveStatus(productID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل الصنف");

            return OperationResult.Ok("تم تعطيل الصنف");
        }
        public Product GetProductDetails(int id)
        {
            var product = GetProductByID(id);

            if (product == null)
                return null;

            product.CategoryInfo = CategoriesService.GetCategoryByID(product.CategoryID);

            product.UnitInfo = UnitsService.GetUnitByID(product.BaseUnitID);

            product.CreatedByUserInfo = UsersService.GetUserById(product.CreatedByUserID);

            return product;
        }

    }


}

