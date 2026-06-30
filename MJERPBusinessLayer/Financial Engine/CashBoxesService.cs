using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Financial_Engine
{
    public class CashBoxesService
    {
        public static List<CashBoxTransactionDTO>
GetCashInventoryOrStatement
(
    int? cashBoxID = null
)
        {
            return CashBoxesDAL
                .GetCashInventoryOrStatement
                (
                    cashBoxID
                );
        }
        public static List<CashBox> GetAllCashBoxes()
        {
            return CashBoxesDAL.GetAllCashBoxes();
        }

        public static CashBox GetCashBoxByID(int id)
        {
            return CashBoxesDAL.GetCashBoxByID(id);
        }

        public OperationResult CreateCashBox(CashBox cashBox)
        {
            if (string.IsNullOrWhiteSpace(cashBox.CashBoxName))
                return OperationResult.Fail("اسم الصندوق مطلوب");

            if (CashBoxesDAL.CashBoxExistsByName(cashBox.CashBoxName))
                return OperationResult.Fail("اسم الصندوق موجود بالفعل");

            cashBox.IsActive = true;
            cashBox.CreatedDate = DateTime.Now;

            int id = CashBoxesDAL.Insert(cashBox);

            if (id <= 0)
                return OperationResult.Fail("فشل في إضافة الصندوق");

            cashBox.CashBoxID = id;

            return OperationResult.Ok("تم إضافة الصندوق بنجاح");
        }
        public static CashBoxBalanceDTO
   GetCashBoxBalance(int cashBoxID)
        {
            if (cashBoxID <= 0)
                return null;

            return CashBoxesDAL
                .GetCashBoxBalance
                (
                    cashBoxID
                );
        }

        public OperationResult UpdateCashBox(CashBox cashBox)
        {
            if (cashBox.CashBoxID <= 0)
                return OperationResult.Fail("معرف الصندوق غير صالح");

            if (string.IsNullOrWhiteSpace(cashBox.CashBoxName))
                return OperationResult.Fail("اسم الصندوق مطلوب");

            if (CashBoxesDAL.CashBoxExistsByNameExceptID(cashBox.CashBoxName, cashBox.CashBoxID))
                return OperationResult.Fail("اسم الصندوق موجود بالفعل");

            bool updated = CashBoxesDAL.Update(cashBox);

            if (!updated)
                return OperationResult.Fail("فشل في تحديث الصندوق");

            return OperationResult.Ok("تم تحديث الصندوق بنجاح");
        }

        public OperationResult ActivateCashBox(int cashBoxID)
        {
            if (cashBoxID <= 0)
                return OperationResult.Fail("معرف الصندوق غير صالح");

            bool activated = CashBoxesDAL.SetCashBoxActiveStatus(cashBoxID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل الصندوق");

            return OperationResult.Ok("تم تفعيل الصندوق");
        }

        public OperationResult DeactivateCashBox(int cashBoxID)
        {
            if (cashBoxID <= 0)
                return OperationResult.Fail("معرف الصندوق غير صالح");

            bool deactivated = CashBoxesDAL.SetCashBoxActiveStatus(cashBoxID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل الصندوق");

            return OperationResult.Ok("تم تعطيل الصندوق");
        }
    }
}
