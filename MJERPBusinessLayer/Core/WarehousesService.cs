using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Core
{
    public class WarehousesService
    {
        public static List<Warehouse> GetAllWarehouses()
        {
            return WarehousesDAL.GetAllWarehouses();
        }

        public static List<InventoryDTO> GetInventory
  (int? warehouseID = null)
        {
            return  WarehousesDAL.GetInventory(warehouseID);
        }

        public OperationResult UpdateWarehouse
(
    Warehouse warehouse,
    List<int> branchIDs
)
        {
            if (warehouse.WarehouseID <= 0)
            {
                return OperationResult.Fail
                    ("معرف المخزن غير صالح");
            }

            if (string.IsNullOrWhiteSpace
                (warehouse.WarehouseName))
            {
                return OperationResult.Fail
                    ("اسم المخزن مطلوب");
            }

            using (SqlConnection connection =
                new SqlConnection
                (
                    clsDataSettings.ConnectionString
                ))
            {
                connection.Open();

                SqlTransaction transaction =
                    connection.BeginTransaction();

                try
                {
                    // 🔥 تحديث المخزن
                    bool updated =
                        WarehousesDAL.Update
                        (
                            warehouse,
                            connection,
                            transaction
                        );

                    if (!updated)
                    {
                        transaction.Rollback();

                        return OperationResult.Fail
                            ("فشل تحديث المخزن");
                    }

                    // 🔥 حذف الربط القديم
                    BranchWarehouseDAL
                        .DeleteByWarehouseID
                        (
                            warehouse.WarehouseID,
                            connection,
                            transaction
                        );

                    // 🔥 إعادة الربط
                    foreach (int branchID in branchIDs)
                    {
                        bool inserted =
                            BranchWarehouseDAL.Insert
                            (
                                branchID,
                                warehouse.WarehouseID,
                                connection,
                                transaction
                            );

                        if (!inserted)
                        {
                            transaction.Rollback();

                            return OperationResult.Fail
                                ("فشل تحديث الفروع");
                        }
                    }

                    transaction.Commit();

                    return OperationResult.Ok
                        ("تم تحديث المخزن بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    return OperationResult.Fail
                        (ex.Message);
                }
            }
        }
        public OperationResult CreateWarehouse
(
    Warehouse warehouse,
    List<int> branchIDs
)
        {
            if (string.IsNullOrWhiteSpace
                (warehouse.WarehouseName))
            {
                return OperationResult.Fail
                    ("اسم المخزن مطلوب");
            }

            using (SqlConnection connection =
                new SqlConnection
                (
                    clsDataSettings.ConnectionString
                ))
            {
                connection.Open();

                SqlTransaction transaction =
                    connection.BeginTransaction();

                try
                {
                    warehouse.CreatedDate =
                        DateTime.Now;

                    warehouse.IsActive = true;

                    // 🔥 إضافة المخزن
                    int warehouseID =
                        WarehousesDAL.Insert
                        (
                            warehouse,
                            connection,
                            transaction
                        );

                    if (warehouseID <= 0)
                    {
                        transaction.Rollback();

                        return OperationResult.Fail
                            ("فشل إضافة المخزن");
                    }

                    // 🔥 ربط الفروع
                    foreach (int branchID in branchIDs)
                    {
                        bool inserted =
                            BranchWarehouseDAL.Insert
                            (
                                branchID,
                                warehouseID,
                                connection,
                                transaction
                            );

                        if (!inserted)
                        {
                            transaction.Rollback();

                            return OperationResult.Fail
                                ("فشل ربط الفروع");
                        }
                    }

                    // ✅ نجاح
                    transaction.Commit();

                    return OperationResult.Ok
                        ("تم إنشاء المخزن بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    return OperationResult.Fail
                        (ex.Message);
                }
            }
        }

        public static Warehouse GetWarehouseByID(int id)
        {
            return WarehousesDAL.GetWarehouseByID(id);
        }


        public OperationResult CreateWarehouse(Warehouse warehouse)
        {
            if (string.IsNullOrWhiteSpace(warehouse.WarehouseName))
                return OperationResult.Fail("اسم المخزن مطلوب");

          

            warehouse.CreatedDate = DateTime.Now;
            warehouse.IsActive = true;

            int newID = WarehousesDAL.Insert(warehouse);

            if (newID <= 0)
                return OperationResult.Fail("فشل في إنشاء المخزن");

            warehouse.WarehouseID = newID;

            return OperationResult.Ok("تم إنشاء المخزن بنجاح");
        }


        public OperationResult UpdateWarehouse(Warehouse warehouse)
        {
            if (warehouse.WarehouseID <= 0)
                return OperationResult.Fail("معرف المخزن غير صالح");

            if (string.IsNullOrWhiteSpace(warehouse.WarehouseName))
                return OperationResult.Fail("اسم المخزن مطلوب");

          
            bool updated = WarehousesDAL.Update(warehouse);

            if (!updated)
                return OperationResult.Fail("فشل في تحديث المخزن");

            return OperationResult.Ok("تم تحديث المخزن بنجاح");
        }


        public OperationResult ActivateWarehouse(int warehouseID)
        {
            if (warehouseID <= 0)
                return OperationResult.Fail("معرف المخزن غير صالح");

            bool activated = WarehousesDAL.SetWarehouseActiveStatus(warehouseID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل المخزن");

            return OperationResult.Ok("تم تفعيل المخزن");
        }


        public OperationResult DeactivateWarehouse(int warehouseID)
        {
            if (warehouseID <= 0)
                return OperationResult.Fail("معرف المخزن غير صالح");

            bool deactivated = WarehousesDAL.SetWarehouseActiveStatus(warehouseID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل المخزن");

            return OperationResult.Ok("تم تعطيل المخزن");
        }

    }
}
