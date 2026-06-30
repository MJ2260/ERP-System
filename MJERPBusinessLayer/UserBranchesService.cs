using System.Collections.Generic;
using System.Linq;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Core
{
    public class UserBranchesService
    {
        // 🔥 جلب فروع المستخدم
        public static List<Branch>
            GetBranchesByUserID(int userID)
        {
            return UserBranchesDAL
                .GetBranchesByUserID(userID);
        }

        // 🔥 ربط مستخدم بفروع
        public OperationResult
            AssignBranchesToUser
        (
            int userID,
            List<int> branchIDs
        )
        {
            if (userID <= 0)
            {
                return OperationResult.Fail
                    ("معرف المستخدم غير صالح");
            }

            if (branchIDs == null ||
                !branchIDs.Any())
            {
                return OperationResult.Fail
                    ("يجب اختيار فرع واحد على الأقل");
            }

            // 🔥 حذف القديم
            UserBranchesDAL
                .DeleteByUserID(userID);

            // 🔥 إضافة الجديد
            foreach (int branchID in branchIDs)
            {
                if (branchID <= 0)
                    continue;

                UserBranchesDAL.Insert
                (
                    userID,
                    branchID
                );
            }

            return OperationResult.Ok
                ("تم ربط الفروع بالمستخدم");
        }

        // 🔥 حذف ربط
        public OperationResult RemoveBranch
        (
            int userID,
            int branchID
        )
        {
            bool deleted =
                UserBranchesDAL.Delete
                (
                    userID,
                    branchID
                );

            if (!deleted)
            {
                return OperationResult.Fail
                    ("فشل حذف الربط");
            }

            return OperationResult.Ok
                ("تم حذف الربط");
        }
    }
}