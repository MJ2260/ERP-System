using System;
using System.Collections.Generic;
using System.Linq;
using Entities;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Core
{
    public class BranchWarehouseService
    {
        // 1️⃣ جلب مخازن فرع

        public static List<Branch>
    GetBranchesByWarehouseID(int warehouseID)
        {
            return BranchWarehouseDAL
                .GetBranchesByWarehouseID(warehouseID);
        }
        public static List<Warehouse> GetWarehousesByBranchID(int branchID)
        {
            return BranchWarehouseDAL.GetWarehousesByBranchID(branchID);
        }

        public static List<WarehouseDTO> GetWarehousesByUserID(int userID)
        {
            return BranchWarehouseDAL.GetWarehousesByUserID(userID);
        }


        // 2️⃣ ربط فرع بمجموعة مخازن (الأهم)
        public OperationResult AssignWarehousesToBranch(int branchID, List<int> warehouseIDs)
        {
            if (branchID <= 0)
                return OperationResult.Fail("معرف الفرع غير صالح");

            if (warehouseIDs == null || !warehouseIDs.Any())
                return OperationResult.Fail("يجب اختيار مخزن واحد على الأقل");

            // نحذف الربط القديم
            BranchWarehouseDAL.DeleteByBranchID(branchID);

            // نضيف الربط الجديد
            foreach (var warehouseID in warehouseIDs)
            {
                if (warehouseID <= 0)
                    continue;

                BranchWarehouseDAL.Insert(branchID, warehouseID);
            }

            return OperationResult.Ok("تم ربط المخازن بالفرع بنجاح");
        }

        // 3️⃣ إضافة ربط واحد (اختياري)
        public OperationResult AddWarehouseToBranch(int branchID, int warehouseID)
        {
            if (branchID <= 0)
                return OperationResult.Fail("معرف الفرع غير صالح");

            if (warehouseID <= 0)
                return OperationResult.Fail("معرف المخزن غير صالح");

            bool inserted = BranchWarehouseDAL.Insert(branchID, warehouseID);

            if (!inserted)
                return OperationResult.Fail("فشل في ربط المخزن");

            return OperationResult.Ok("تم ربط المخزن بالفرع");
        }

        // 4️⃣ حذف ربط واحد
        public OperationResult RemoveWarehouseFromBranch(int branchID, int warehouseID)
        {
            if (branchID <= 0 || warehouseID <= 0)
                return OperationResult.Fail("بيانات غير صالحة");

            bool deleted = BranchWarehouseDAL.Delete(branchID, warehouseID);

            if (!deleted)
                return OperationResult.Fail("فشل في حذف الربط");

            return OperationResult.Ok("تم حذف الربط بنجاح");
        }

        // 5️⃣ حذف كل مخازن فرع
        public OperationResult ClearBranchWarehouses(int branchID)
        {
            if (branchID <= 0)
                return OperationResult.Fail("معرف الفرع غير صالح");

            BranchWarehouseDAL.DeleteByBranchID(branchID);

            return OperationResult.Ok("تم حذف جميع مخازن الفرع");
        }
    }
}