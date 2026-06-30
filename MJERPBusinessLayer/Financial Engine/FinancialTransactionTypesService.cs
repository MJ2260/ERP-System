using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Financial_Engine
{
    public class FinancialTransactionTypesService
    {
        public static List<FinancialTransactionType> GetAllFinancialTransactionTypes()
        {
            return FinancialTransactionTypesDAL.GetAllFinancialTransactionTypes();
        }

        public static FinancialTransactionType GetFinancialTransactionTypeByID(int id)
        {
            return FinancialTransactionTypesDAL.GetFinancialTransactionTypeByID(id);
        }

        public OperationResult CreateFinancialTransactionType(FinancialTransactionType type)
        {
            if (string.IsNullOrWhiteSpace(type.TypeName))
                return OperationResult.Fail("اسم النوع مطلوب");

            if (FinancialTransactionTypesDAL.FinancialTransactionTypeExistsByName(type.TypeName))
                return OperationResult.Fail("اسم النوع موجود بالفعل");

            type.IsActive = true;

            int id = FinancialTransactionTypesDAL.Insert(type);

            if (id <= 0)
                return OperationResult.Fail("فشل في إضافة النوع");

            type.FinancialTransactionTypeID = id;

            return OperationResult.Ok("تمت إضافة النوع بنجاح");
        }

        public OperationResult UpdateFinancialTransactionType(FinancialTransactionType type)
        {
            if (type.FinancialTransactionTypeID <= 0)
                return OperationResult.Fail("المعرف غير صالح");

            if (string.IsNullOrWhiteSpace(type.TypeName))
                return OperationResult.Fail("اسم النوع مطلوب");

            if (FinancialTransactionTypesDAL
                .FinancialTransactionTypeExistsByNameExceptID(type.TypeName, type.FinancialTransactionTypeID))
                return OperationResult.Fail("اسم النوع موجود بالفعل");

            bool updated = FinancialTransactionTypesDAL.Update(type);

            if (!updated)
                return OperationResult.Fail("فشل في تحديث النوع");

            return OperationResult.Ok("تم تحديث النوع بنجاح");
        }

        public OperationResult ActivateFinancialTransactionType(int id)
        {
            if (id <= 0)
                return OperationResult.Fail("المعرف غير صالح");

            bool activated = FinancialTransactionTypesDAL.SetFinancialTransactionTypeActiveStatus(id, true);

            if (!activated)
                return OperationResult.Fail("فشل في التفعيل");

            return OperationResult.Ok("تم التفعيل");
        }

        public OperationResult DeactivateFinancialTransactionType(int id)
        {
            if (id <= 0)
                return OperationResult.Fail("المعرف غير صالح");

            bool deactivated = FinancialTransactionTypesDAL.SetFinancialTransactionTypeActiveStatus(id, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في التعطيل");

            return OperationResult.Ok("تم التعطيل");
        }
    }
}
