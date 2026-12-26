using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPBusinessLayer.AuditLog_Engine;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer
{
    public class SuppliersService
    {
        public static int GetSuppliersCount()
        {
            return SuppliersDAL
                .GetSuppliersCount();
        }

        public static List<SupplierDTO>
        GetAllSuppliers(string search = null)
        {
            return SuppliersDAL
                .GetAllSuppliers(search);
        }
        public  static List<Supplier> GetAllSuppliers()
        {
            return SuppliersDAL.GetAllSuppliers();
        }

        public static TopSupplierDebtDTO
GetTopSupplierDebt()
        {
            return SuppliersDAL
                .GetTopSupplierDebt();
        }

        public static Supplier GetSupplierByID(int id)
        {
            return SuppliersDAL.GetSupplierByID(id);
        }


        public OperationResult CreateSupplier(Supplier supplier)
        {
            if (supplier == null)
                return OperationResult.Fail("بيانات المورد غير صالحة");

            if (string.IsNullOrWhiteSpace(supplier.SupplierName))
                return OperationResult.Fail("اسم المورد مطلوب");

            if (!UsersDAL.UserIDExists(supplier.CreatedByUserID))
                return OperationResult.Fail("المستخدم غير موجود");

            supplier.SupplierName = supplier.SupplierName.Trim();
            supplier.Phone = supplier.Phone?.Trim();
            supplier.Address = supplier.Address?.Trim();
            supplier.Notes = supplier.Notes?.Trim();

            // 🔒 منع تكرار اسم المورد أو رقم هاتفه
            var existingSuppliers = SuppliersDAL.GetAllSuppliers();
            if (existingSuppliers != null)
            {
                if (existingSuppliers.Any(s => string.Equals(s.SupplierName?.Trim(), supplier.SupplierName, StringComparison.OrdinalIgnoreCase)))
                    return OperationResult.Fail("يوجد مورد مسجل بهذا الاسم مسبقاً!");

                if (!string.IsNullOrWhiteSpace(supplier.Phone) &&
                    existingSuppliers.Any(s => string.Equals(s.Phone?.Trim(), supplier.Phone, StringComparison.OrdinalIgnoreCase)))
                    return OperationResult.Fail("رقم الهاتف مستخدم لمورد آخر مسبقاً!");
            }

            supplier.CreatedDate = DateTime.Now;
            supplier.IsActive = true;

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    int newID = SuppliersDAL.Insert(supplier, connection, transaction);
                    if (newID <= 0)
                        throw new Exception("فشل في إنشاء المورد");

                    supplier.SupplierID = newID;

                    AuditLogService auditService = new AuditLogService();
                    AuditLog log = new AuditLog
                    {
                        TableName = "Suppliers",
                        RecordID = newID,
                        ActionType = "Insert",
                        OldValue = null,
                        NewValue = $"تم إنشاء مورد: {supplier.SupplierName}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = supplier.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);
                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();
                    return OperationResult.Ok("تم إنشاء المورد بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail("فشل في إنشاء المورد: " + ex.Message);
                }
            }
        }


        public OperationResult UpdateSupplier(Supplier supplier)
        {
            if (supplier == null)
                return OperationResult.Fail("بيانات المورد غير صالحة");

            if (supplier.SupplierID <= 0)
                return OperationResult.Fail("معرف المورد غير صالح");

            var oldSupplier = SuppliersDAL.GetSupplierByID(supplier.SupplierID);
            if (oldSupplier == null)
                return OperationResult.Fail("المورد غير موجود");

            supplier.SupplierName = supplier.SupplierName?.Trim();
            supplier.Phone = supplier.Phone?.Trim();
            supplier.Address = supplier.Address?.Trim();
            supplier.Notes = supplier.Notes?.Trim();

            if (string.IsNullOrWhiteSpace(supplier.SupplierName))
                return OperationResult.Fail("اسم المورد مطلوب");

            // 🔒 منع تكرار الاسم أو رقم الهاتف لمورد آخر
            var existingSuppliers = SuppliersDAL.GetAllSuppliers();
            if (existingSuppliers != null)
            {
                if (existingSuppliers.Any(s => s.SupplierID != supplier.SupplierID &&
                    string.Equals(s.SupplierName?.Trim(), supplier.SupplierName, StringComparison.OrdinalIgnoreCase)))
                    return OperationResult.Fail("يوجد مورد آخر مسجل بهذا الاسم مسبقاً!");

                if (!string.IsNullOrWhiteSpace(supplier.Phone) &&
                    existingSuppliers.Any(s => s.SupplierID != supplier.SupplierID &&
                    string.Equals(s.Phone?.Trim(), supplier.Phone, StringComparison.OrdinalIgnoreCase)))
                    return OperationResult.Fail("رقم الهاتف مستخدم لمورد آخر مسبقاً!");
            }

            // 🔒 منع تعطيل مورد عليه دين قائم
            if (!supplier.IsActive && oldSupplier.IsActive)
            {
                var supplierDto = SuppliersDAL.GetAllSuppliers(null)?.FirstOrDefault(s => s.SupplierID == supplier.SupplierID);
                if (supplierDto != null && supplierDto.CurrentBalance != 0)
                    return OperationResult.Fail($"لا يمكن تعطيل المورد لوجود رصيد مالي قائم ({supplierDto.CurrentBalance:N0})!");
            }

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    bool updated = SuppliersDAL.Update(supplier, connection, transaction);
                    if (!updated)
                        throw new Exception("فشل في تحديث المورد");

                    AuditLogService auditService = new AuditLogService();
                    AuditLog log = new AuditLog
                    {
                        TableName = "Suppliers",
                        RecordID = supplier.SupplierID,
                        ActionType = "Update",
                        OldValue = $"الاسم القديم: {oldSupplier.SupplierName}",
                        NewValue = $"الاسم الجديد: {supplier.SupplierName}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = supplier.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);
                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();
                    return OperationResult.Ok("تم تحديث المورد بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail("فشل في تحديث المورد: " + ex.Message);
                }
            }
        }


        public OperationResult ActivateSupplier(int supplierID)
        {
            if (supplierID <= 0)
                return OperationResult.Fail("معرف المورد غير صالح");

            bool activated = SuppliersDAL.SetSupplierActiveStatus(supplierID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل المورد");

            return OperationResult.Ok("تم تفعيل المورد بنجاح");
        }


        public OperationResult DeactivateSupplier(int supplierID)
        {
            if (supplierID <= 0)
                return OperationResult.Fail("معرف المورد غير صالح");

            var supplierDto = SuppliersDAL.GetAllSuppliers(null)?.FirstOrDefault(s => s.SupplierID == supplierID);
            if (supplierDto != null && supplierDto.CurrentBalance != 0)
                return OperationResult.Fail($"لا يمكن تعطيل المورد لوجود رصيد مالي قائم ({supplierDto.CurrentBalance:N0})!");

            bool deactivated = SuppliersDAL.SetSupplierActiveStatus(supplierID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل المورد");

            return OperationResult.Ok("تم تعطيل المورد بنجاح");
        }

    }

}
