using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Product_Engine
{
    public class CategoriesService
    {
        public static List<Category> GetAllCategories()
        {
            return CategoriesDAL.GetAllCategories();
        }

        public static OperationResult<List<VariantGridDto>> GetProductsByCategory(string category)
        {
            var list = CategoriesDAL.GetProductsByCategory(category);

            if (list == null || list.Count == 0)
                return OperationResult<List<VariantGridDto>>.Fail("ماكو منتجات");

            return OperationResult<List<VariantGridDto>>.Ok(list);
        }
        public static Category GetCategoryByID(int id)
        {
            return CategoriesDAL.GetCategoryByID(id);
        }
        public OperationResult CreateCategory(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.CategoryName))
                return OperationResult.Fail("اسم التصنيف مطلوب");

            if (CategoriesDAL.CategoryExistsByName(category.CategoryName))
                return OperationResult.Fail("اسم التصنيف موجود بالفعل");

            category.IsActive = true;
            category.CreatedDate = DateTime.Now;

            int id = CategoriesDAL.Insert(category);

            if (id <= 0)
                return OperationResult.Fail("فشل في إضافة التصنيف");

            category.CategoryID = id;

            return OperationResult.Ok("تمت إضافة التصنيف بنجاح");
        }
        public OperationResult UpdateCategory(Category category)
        {
            if (category.CategoryID <= 0)
                return OperationResult.Fail("معرف التصنيف غير صالح");

            if (string.IsNullOrWhiteSpace(category.CategoryName))
                return OperationResult.Fail("اسم التصنيف مطلوب");

            if (CategoriesDAL.CategoryExistsByNameExceptID(category.CategoryName, category.CategoryID))
                return OperationResult.Fail("اسم التصنيف موجود بالفعل");

            bool updated = CategoriesDAL.Update(category);

            if (!updated)
                return OperationResult.Fail("فشل في تحديث التصنيف");

            return OperationResult.Ok("تم تحديث التصنيف بنجاح");
        }
        public OperationResult ActivateCategory(int categoryID)
        {
            if (categoryID <= 0)
                return OperationResult.Fail("معرف التصنيف غير صالح");

            bool activated = CategoriesDAL.SetCategoryActiveStatus(categoryID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل التصنيف");

            return OperationResult.Ok("تم تفعيل التصنيف");
        }
        public OperationResult DeactivateCategory(int categoryID)
        {
            if (categoryID <= 0)
                return OperationResult.Fail("معرف التصنيف غير صالح");

            bool deactivated = CategoriesDAL.SetCategoryActiveStatus(categoryID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل التصنيف");

            return OperationResult.Ok("تم تعطيل التصنيف");
        }
    }
}
