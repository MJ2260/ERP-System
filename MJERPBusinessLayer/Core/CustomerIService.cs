using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Entities;
using MJERPBusinessLayer.AuditLog_Engine;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Core
{
    public class CustomerIService
    {
        public static decimal
GetCustomerDebt
(
    int customerID
)
        {
            return CustomersDAL
                .GetCustomerDebt(customerID);
        }
        public static TopDebtCustomerDTO
GetTopDebtCustomer()
        {
            return CustomersDAL
                .GetTopDebtCustomer();
        }
        public static decimal GetTotalCustomersDebts()
        {
            return CustomersDAL
                .GetTotalCustomersDebt();
        }
        public static int GetCustomersCount()
        {
            return CustomersDAL
                .GetCustomersCount();
        }

        public static List<CustomerBalanceDTO>
    GetCustomersWithBalance
(
    string search = null
)
        {
            return CustomersDAL
                .GetCustomersWithBalance(search);
        }

        public static List<Customer> GetAllCustomers()
        {
            return CustomersDAL.GetAllCustomers();
        }

        public static Customer GetCustomerByID(int id)
        {
            return CustomersDAL.GetCustomerByID(id);
        }
        public static List<CustomerDTO>
GetCustomers
(
    string search = null
)
        {
            return CustomersDAL
                .GetCustomers(search);
        }
        public OperationResult<int> CreateCustomer(Customer customer)
        {
            if (customer == null)
                return OperationResult<int>.Fail("بيانات الزبون غير صالحة");

            if (string.IsNullOrWhiteSpace(customer.FullName))
                return OperationResult<int>.Fail("اسم الزبون مطلوب");

            if (!UsersDAL.UserIDExists(customer.CreatedByUserID))
                return OperationResult<int>.Fail("رقم المستخدم غير صحيح");

            customer.FullName = customer.FullName.Trim();
            customer.CreatedDate = DateTime.Now;
            customer.IsActive = true;

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 1. Insert
                    int newID = CustomersDAL.Insert(customer, connection, transaction);

                    if (newID <= 0)
                        throw new Exception("فشل في إنشاء الزبون");

                    customer.CustomerID = newID;

                    // 2. Audit
                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "Customers",
                        RecordID = newID,
                        ActionType = "Insert",
                        OldValue = null,
                        NewValue = $"تم إنشاء زبون: {customer.FullName}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = customer.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                    return OperationResult<int>.Ok(newID,"تم إنشاء الزبون بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult<int>.Fail("فشل في إنشاء الزبون: " + ex.Message);
                }
            }
        }


        public OperationResult UpdateCustomer(Customer customer)
        {
            if (customer == null)
                return OperationResult.Fail("بيانات الزبون غير صالحة");

            if (customer.CustomerID <= 0)
                return OperationResult.Fail("معرف الزبون غير صالح");

            var oldCustomer = CustomersDAL.GetCustomerByID(customer.CustomerID);

            if (oldCustomer == null)
                return OperationResult.Fail("الزبون غير موجود");

            // 🔒 حماية الزبون الافتراضي (نقدي / دفع إلكتروني) رقم 1
            if (customer.CustomerID == 1 || (oldCustomer.FullName != null && oldCustomer.FullName.Contains("زبون نقدي")))
                return OperationResult.Fail("لا يمكن تعديل بيانات الزبون الافتراضي (نقدي / دفع إلكتروني)");

            customer.FullName = customer.FullName?.Trim();
            customer.Phone = customer.Phone?.Trim();
            customer.Address = customer.Address?.Trim();
            customer.Notes = customer.Notes?.Trim();

            if (string.IsNullOrWhiteSpace(customer.FullName))
                return OperationResult.Fail("اسم الزبون مطلوب");

            // 🔒 منع تكرار الاسم أو رقم الهاتف لغير هذا الزبون
            var existingCustomers = CustomersDAL.GetAllCustomers();
            if (existingCustomers != null)
            {
                if (existingCustomers.Any(c => c.CustomerID != customer.CustomerID &&
                    string.Equals(c.FullName?.Trim(), customer.FullName, StringComparison.OrdinalIgnoreCase)))
                    return OperationResult.Fail("يوجد زبون آخر مسجل بهذا الاسم مسبقاً!");

                if (!string.IsNullOrWhiteSpace(customer.Phone) &&
                    existingCustomers.Any(c => c.CustomerID != customer.CustomerID &&
                    string.Equals(c.Phone?.Trim(), customer.Phone, StringComparison.OrdinalIgnoreCase)))
                    return OperationResult.Fail("رقم الهاتف مستخدم لزبون آخر مسبقاً!");
            }

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    bool updated = CustomersDAL.Update(customer, connection, transaction);

                    if (!updated)
                        throw new Exception("فشل في تحديث الزبون");

                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "Customers",
                        RecordID = customer.CustomerID,
                        ActionType = "Update",
                        OldValue = $"الاسم القديم: {oldCustomer.FullName}",
                        NewValue = $"الاسم الجديد: {customer.FullName}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = customer.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                    return OperationResult.Ok("تم تحديث الزبون بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail("فشل في تحديث الزبون: " + ex.Message);
                }
            
        }
        }


        public OperationResult ActivateCustomer(int customerID)
        {
            if (customerID <= 0)
                return OperationResult.Fail("معرف الزبون غير صالح");

            bool activated = CustomersDAL.SetCustomerActiveStatus(customerID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل الزبون");

            return OperationResult.Ok("تم تفعيل الزبون بنجاح");
        }


        public OperationResult DeactivateCustomer(int customerID)
        {
            if (customerID <= 0)
                return OperationResult.Fail("معرف الزبون غير صالح");

            if (customerID == 1)
                return OperationResult.Fail("لا يمكن تعطيل الزبون الافتراضي (نقدي / دفع إلكتروني)");

            bool deactivated = CustomersDAL.SetCustomerActiveStatus(customerID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل الزبون");

            return OperationResult.Ok("تم تعطيل الزبون بنجاح");
        }
    }
}
