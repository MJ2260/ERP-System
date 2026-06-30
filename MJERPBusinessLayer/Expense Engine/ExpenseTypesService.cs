using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Expense_Engine
{
    public class ExpenseTypesService
    {
        public static List<ExpenseType> GetAllExpenseTypes()
        {
            return ExpenseTypesDAL.GetAllExpenseTypes();
        }

        public static ExpenseType GetExpenseTypeByID(int id)
        {
            return ExpenseTypesDAL.GetExpenseTypeByID(id);
        }

        public static ExpenseType GetExpenseTypeByName(string name)
        {
            return ExpenseTypesDAL.GetExpenseTypeByName(name);
        }

        public OperationResult CreateExpenseType(ExpenseType expenseType)
        {
            if (string.IsNullOrWhiteSpace(expenseType.Name))
                return OperationResult.Fail("اسم نوع المصروف مطلوب");

            var existing = ExpenseTypesDAL.GetExpenseTypeByName(expenseType.Name);

            if (existing != null)
                return OperationResult.Fail("اسم نوع المصروف موجود مسبقاً");

            expenseType.IsActive = true;

            int newID = ExpenseTypesDAL.Insert(expenseType);

            if (newID <= 0)
                return OperationResult.Fail("فشل في إنشاء نوع المصروف");

            expenseType.ExpenseTypeID = newID;

            return OperationResult.Ok("تم إنشاء نوع المصروف بنجاح");
        }

        public OperationResult UpdateExpenseType(ExpenseType expenseType)
        {
            if (expenseType.ExpenseTypeID <= 0)
                return OperationResult.Fail("معرف نوع المصروف غير صالح");

            if (string.IsNullOrWhiteSpace(expenseType.Name))
                return OperationResult.Fail("اسم نوع المصروف مطلوب");

            var existing = ExpenseTypesDAL.GetExpenseTypeByName(expenseType.Name);

            if (existing != null && existing.ExpenseTypeID != expenseType.ExpenseTypeID)
                return OperationResult.Fail("اسم نوع المصروف مستخدم مسبقاً");

            bool updated = ExpenseTypesDAL.Update(expenseType);

            if (!updated)
                return OperationResult.Fail("حدث خطأ أثناء التحديث");

            return OperationResult.Ok("تم تحديث نوع المصروف بنجاح");
        }

        public OperationResult ActivateExpenseType(int expenseTypeID)
        {
            if (expenseTypeID <= 0)
                return OperationResult.Fail("معرف نوع المصروف غير صالح");

            bool activated = ExpenseTypesDAL.SetActiveStatus(expenseTypeID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل نوع المصروف");

            return OperationResult.Ok("تم تفعيل نوع المصروف بنجاح");
        }

        public OperationResult DeactivateExpenseType(int expenseTypeID)
        {
            if (expenseTypeID <= 0)
                return OperationResult.Fail("معرف نوع المصروف غير صالح");

            bool deactivated = ExpenseTypesDAL.SetActiveStatus(expenseTypeID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل نوع المصروف");

            return OperationResult.Ok("تم تعطيل نوع المصروف بنجاح");
        }
    }
}
