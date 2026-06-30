using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Core
{
    public class BranchesService
    {
        public static List<Branch> GetAllBranches()
        {
            return BranchesDAL.GetAllBranches();
        }

        public static Branch GetBranchByID(int id)
        {
            return BranchesDAL.GetBranchByID(id);
        }

        public OperationResult CreateBranch(Branch branch)
        {
            if (string.IsNullOrWhiteSpace(branch.Name))
                return OperationResult.Fail("اسم الفرع مطلوب");

            branch.CreatedAt = DateTime.Now;
            branch.IsActive = true;

            int newID = BranchesDAL.Insert(branch);

            if (newID <= 0)
                return OperationResult.Fail("فشل في إنشاء الفرع");

            branch.BranchID = newID;

            return OperationResult.Ok("تم إنشاء الفرع بنجاح");
        }

        public OperationResult UpdateBranch(Branch branch)
        {
            if (branch.BranchID <= 0)
                return OperationResult.Fail("معرف الفرع غير صالح");

            if (string.IsNullOrWhiteSpace(branch.Name))
                return OperationResult.Fail("اسم الفرع مطلوب");

            bool updated = BranchesDAL.Update(branch);

            if (!updated)
                return OperationResult.Fail("فشل في تحديث الفرع");

            return OperationResult.Ok("تم تحديث الفرع بنجاح");
        }

        public OperationResult ActivateBranch(int branchID)
        {
            if (branchID <= 0)
                return OperationResult.Fail("معرف الفرع غير صالح");

            bool activated = BranchesDAL.SetBranchActiveStatus(branchID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل الفرع");

            return OperationResult.Ok("تم تفعيل الفرع");
        }

        public OperationResult DeactivateBranch(int branchID)
        {
            if (branchID <= 0)
                return OperationResult.Fail("معرف الفرع غير صالح");

            bool deactivated = BranchesDAL.SetBranchActiveStatus(branchID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل الفرع");

            return OperationResult.Ok("تم تعطيل الفرع");
        }
    }
}


