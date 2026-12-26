using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Entities;
using MJERPBusinessLayer.Core;
using MJERPDataLayer;
using Shared.DTOs;

namespace MJERPBusinessLayer.Financial_Engine
{
    public class FinancialTransactionsService
    {
        public static decimal GetTotalExpenses()
        {
            return FinancialTransactionsDAL
                .GetTotalExpenses();
        }
        public static decimal GetTotalLiquidity()
        {
            return FinancialTransactionsDAL
                .GetTotalLiquidity();
        }
        public static decimal GetCashBoxBalance
(
    int cashBoxID
)
        {
         

            return FinancialTransactionsDAL
                .GetCashBoxBalance(cashBoxID);
        }
        public static List<FinancialTransactionDTO>
                GetFinancialTransactions
            (
                int? financialTransactionTypeID = null,
                int? cashBoxID = null
            )
            {
                return FinancialTransactionsDAL
                    .GetFinancialTransactions
                    (
                        financialTransactionTypeID,
                        cashBoxID
                    );
            
             }

        public static decimal GetCustomerBalance(int customerid)
        {
         return FinancialTransactionsDAL.GetCustomerBalance(customerid);
        }

            public static FinancialTransaction GetFinancialTransactionByID(int id)
            {
                return FinancialTransactionsDAL.GetFinancialTransactionByID(id);
            }


            public static List<FinancialTransaction> GetTransactionsByCashBox(int cashBoxID)
            {
                return FinancialTransactionsDAL.GetTransactionsByCashBox(cashBoxID);
            }


            public static List<FinancialTransaction> GetTransactionsByReference(int referenceTypeID, int referenceID)
            {
                return FinancialTransactionsDAL.GetTransactionsByReference(referenceTypeID, referenceID);
            }


            public OperationResult CreateFinancialTransaction(
                FinancialTransaction transaction,
                SqlConnection connection,
                SqlTransaction sqlTransaction)
            {
                // ================= VALIDATION =================

                if (transaction == null)
                    return OperationResult.Fail("بيانات الحركة المالية غير صالحة");

                if (UsersService.GetUserById(transaction.CreatedByUserID) == null)
                    return OperationResult.Fail("المستخدم غير موجود");

                var type = FinancialTransactionTypesService
                    .GetFinancialTransactionTypeByID(transaction.FinancialTransactionTypeID);

                if (type == null)
                    return OperationResult.Fail("نوع الحركة المالية غير موجود");


              

               

                // ================= CASH / CREDIT =================

                if (transaction.CashBoxID != 0)
                {
                    // Cash
                    if (CashBoxesService.GetCashBoxByID(transaction.CashBoxID) == null)
                        return OperationResult.Fail("الصندوق غير موجود");
                }
                else
                {
                    // Credit
                    if (transaction.CustomerID == 1)
                        return OperationResult.Fail("لا يمكن تسجيل دين للزبون الافتراضي");
                }


                // ================= REFERENCE =================

                if (type.RequiresReference)
                {
                    if (transaction.ReferenceID == null || transaction.ReferenceTypeID == null)
                        return OperationResult.Fail("يجب تحديد المرجع للحركة المالية");
                }


            // ================= AMOUNT =================

            if (transaction.Amount == 0)
                return OperationResult.Fail("المبلغ يجب أن لا يكون صفر");


            // ================= DATE =================

            if (transaction.TransactionDate == DateTime.MinValue)
                    transaction.TransactionDate = DateTime.Now;


                // ================= INSERT =================

                int id = FinancialTransactionsDAL.Insert(
                    transaction,
                    connection,
                    sqlTransaction);

                if (id <= 0)
                    return OperationResult.Fail("فشل تسجيل الحركة المالية");

                transaction.FinancialTransactionID = id;

                return OperationResult.Ok("تم تسجيل الحركة المالية بنجاح");
            }

        public OperationResult CreateReturnPaymentToCustomer( FinancialTransaction transaction)
        {
            // ================= VALIDATION =================

            if (transaction == null)
                return OperationResult
                    .Fail("بيانات الحركة المالية غير صالحة");

            if
            (UsersService.GetUserById(transaction.CreatedByUserID) == null)
            {
                return OperationResult
                    .Fail("المستخدم غير موجود");
            }

            var type =
                FinancialTransactionTypesService
                .GetFinancialTransactionTypeByID
                (
                    transaction
                    .FinancialTransactionTypeID
                );

            if (type == null)
            {
                return OperationResult
                    .Fail("نوع الحركة المالية غير موجود");
            }

            // ================= CUSTOMER =================

            if
            (transaction.CustomerID <= 0)
            {
                return OperationResult
                    .Fail("يجب تحديد الزبون");
            }

            var customer = CustomerIService .GetCustomerByID( transaction.CustomerID.Value );
            if (customer == null)
            {
                return OperationResult
                    .Fail("الزبون غير موجود");
            }

            // ================= CASHBOX =================

            if
            (transaction.CashBoxID <= 0)
            {
                return OperationResult
                    .Fail("يجب تحديد الصندوق");
            }

            var cashBox =CashBoxesService.GetCashBoxByID(transaction.CashBoxID);
            if (cashBox == null)
            {
                return OperationResult
                    .Fail("الصندوق غير موجود");
            }

            // ================= AMOUNT =================

            if (transaction.Amount <= 0)
            {
                return OperationResult
                    .Fail("المبلغ يجب أن يكون أكبر من صفر");
            }

            // ================= DATE =================

            if
            (transaction.TransactionDate == DateTime.MinValue)
            {
                transaction.TransactionDate =
                    DateTime.Now;
            }

            transaction.FinancialTransactionTypeID = 11; // ارجاع للزبون

            using
            (SqlConnection connection =new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();

                SqlTransaction sqlTransaction =
                    connection.BeginTransaction();

                try
                {
                    // ================= INSERT =================

                    int id =
                        FinancialTransactionsDAL
                        .Insert
                        (
                            transaction,
                            connection,
                            sqlTransaction
                        );

                    if (id <= 0)
                        throw new Exception( "فشل تسجيل الحركة المالية");

                    transaction
                        .FinancialTransactionID = id;

                    sqlTransaction.Commit();

                    return OperationResult.Ok("تم إرجاع المبلغ للزبون بنجاح");
                }
                catch (Exception ex)
                {
                    sqlTransaction.Rollback();

                    return OperationResult.Fail
                    (
                        ex.Message
                    );
                }
            }
        }

        public static OperationResult CreateOpeningBalance(FinancialTransaction transaction)
            {
                if (transaction == null)
                    return OperationResult.Fail("بيانات الرصيد الافتتاحي غير صالحة");

                if (transaction.CashBoxID == 0)
                    return OperationResult.Fail("الرصيد الافتتاحي يجب أن يكون نقدي/اكتروني");

                if (CashBoxesService.GetCashBoxByID(transaction.CashBoxID) == null)
                    return OperationResult.Fail("الصندوق غير موجود");

                if (UsersService.GetUserById(transaction.CreatedByUserID) == null)
                    return OperationResult.Fail("المستخدم غير موجود");

                var type = FinancialTransactionTypesService
                    .GetFinancialTransactionTypeByID(transaction.FinancialTransactionTypeID);

                if (type == null)
                    return OperationResult.Fail("نوع الحركة المالية غير موجود");

                if (type.TypeName != "رصيد افتتاحي")
                    return OperationResult.Fail("هذه العملية مخصصة للرصيد الافتتاحي فقط");

                if (transaction.Amount <= 0)
                    return OperationResult.Fail("المبلغ يجب أن يكون أكبر من صفر");


                transaction.TransactionDate = DateTime.Now;

                int id = FinancialTransactionsDAL.Insert(transaction);

                if (id <= 0)
                    return OperationResult.Fail("فشل تسجيل الرصيد الافتتاحي");

                transaction.FinancialTransactionID = id;

                return OperationResult.Ok("تم تسجيل الرصيد الافتتاحي بنجاح");
            }

        public static OperationResult ZeroOutCashBox(int cashBoxID, int userID, string notes = "تصفير الصندوق / مسحوبات شخصية")
        {
            if (cashBoxID <= 0)
                return OperationResult.Fail("يرجى اختيار صندوق صالح");

            var cashBox = CashBoxesService.GetCashBoxByID(cashBoxID);
            if (cashBox == null)
                return OperationResult.Fail("الصندوق غير موجود");

            if (UsersService.GetUserById(userID) == null)
                return OperationResult.Fail("المستخدم غير موجود");

            decimal currentBalance = GetCashBoxBalance(cashBoxID);
            if (currentBalance <= 0)
                return OperationResult.Fail("رصيد الصندوق صفر بالفعل، لا يوجد مبلغ لسحبه");

            // جلب ID نوع الحركة الجديد (مسحوبات شخصية / تصفير صندوق)
            var zeroType = FinancialTransactionTypesService
                .GetAllFinancialTransactionTypes()
                .FirstOrDefault(t => t.TypeName == "مسحوبات شخصية / تصفير صندوق");

            if (zeroType == null)
                return OperationResult.Fail("نوع الحركة (مسحوبات شخصية / تصفير صندوق) غير معرف في قاعدة البيانات");

            FinancialTransaction transaction = new FinancialTransaction
            {
                CashBoxID = cashBoxID,
                FinancialTransactionTypeID = zeroType.FinancialTransactionTypeID,
                Amount = currentBalance,
                TransactionDate = DateTime.Now,
                Notes = notes,
                CreatedByUserID = userID
            };

            int id = FinancialTransactionsDAL.Insert(transaction);
            if (id <= 0)
                return OperationResult.Fail("فشل تسجيل عملية تصفير الصندوق");

            return OperationResult.Ok($"تم تصفير صندوق ({cashBox.CashBoxName}) وسحب مبلغ {currentBalance:N0} بنجاح");
        }

        public static OperationResult TransferBetweenCashBoxes(
    int fromCashBoxID,
    int toCashBoxID,
    decimal amount,
    int userID,
    string notes = "")
        {
            if (fromCashBoxID <= 0 || toCashBoxID <= 0)
                return OperationResult.Fail("يرجى اختيار صندوقي المصدر والوجهة بشكل صحيح");

            if (fromCashBoxID == toCashBoxID)
                return OperationResult.Fail("لا يمكن التحويل إلى نفس الصندوق");

            if (amount <= 0)
                return OperationResult.Fail("مبلغ التحويل يجب أن يكون أكبر من صفر");

            var fromBox = CashBoxesService.GetCashBoxByID(fromCashBoxID);
            var toBox = CashBoxesService.GetCashBoxByID(toCashBoxID);

            if (fromBox == null || toBox == null)
                return OperationResult.Fail("أحد الصناديق المحددة غير موجود");

            if (UsersService.GetUserById(userID) == null)
                return OperationResult.Fail("المستخدم غير موجود");

            decimal sourceBalance = GetCashBoxBalance(fromCashBoxID);
            if (amount > sourceBalance)
                return OperationResult.Fail($"رصيد صندوق ({fromBox.CashBoxName}) غير كافٍ. الرصيد المتوفر: {sourceBalance:N0}");

            var allTypes = FinancialTransactionTypesService.GetAllFinancialTransactionTypes();
            var outType = allTypes.FirstOrDefault(t => t.TypeName == "تحويل صادر من صندوق");
            var inType = allTypes.FirstOrDefault(t => t.TypeName == "تحويل وارد إلى صندوق");

            if (outType == null || inType == null)
                return OperationResult.Fail("أنواع حركات التحويل بين الصناديق غير معرفة في قاعدة البيانات");

            DateTime now = DateTime.Now;
            string outNotes = string.IsNullOrWhiteSpace(notes)
                ? $"تحويل إلى {toBox.CashBoxName}"
                : $"تحويل إلى {toBox.CashBoxName} - {notes}";

            string inNotes = string.IsNullOrWhiteSpace(notes)
                ? $"تحويل من {fromBox.CashBoxName}"
                : $"تحويل من {fromBox.CashBoxName} - {notes}";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction sqlTransaction = connection.BeginTransaction();

                try
                {
                    // 1. تسجيل حركة الصادر من الصندوق الأول
                    FinancialTransaction outTx = new FinancialTransaction
                    {
                        CashBoxID = fromCashBoxID,
                        FinancialTransactionTypeID = outType.FinancialTransactionTypeID,
                        Amount = amount,
                        TransactionDate = now,
                        Notes = outNotes,
                        CreatedByUserID = userID
                    };

                    int outId = FinancialTransactionsDAL.Insert(outTx, connection, sqlTransaction);
                    if (outId <= 0)
                        throw new Exception("فشل تسجيل حركة التحويل الصادر");

                    // 2. تسجيل حركة الوارد إلى الصندوق الثاني
                    FinancialTransaction inTx = new FinancialTransaction
                    {
                        CashBoxID = toCashBoxID,
                        FinancialTransactionTypeID = inType.FinancialTransactionTypeID,
                        Amount = amount,
                        TransactionDate = now,
                        Notes = inNotes,
                        CreatedByUserID = userID
                    };

                    int inId = FinancialTransactionsDAL.Insert(inTx, connection, sqlTransaction);
                    if (inId <= 0)
                        throw new Exception("فشل تسجيل حركة التحويل الوارد");

                    sqlTransaction.Commit();
                    return OperationResult.Ok($"تم تحويل مبلغ {amount:N0} من ({fromBox.CashBoxName}) إلى ({toBox.CashBoxName}) بنجاح");
                }
                catch (Exception ex)
                {
                    sqlTransaction.Rollback();
                    return OperationResult.Fail(ex.Message);
                }
            }
        }
    }


    
}

