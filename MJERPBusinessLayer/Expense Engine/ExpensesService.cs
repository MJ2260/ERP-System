using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;
using MJERPBusinessLayer.AuditLog_Engine;
using MJERPBusinessLayer.Financial_Engine;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Expense_Engine
{
    public class ExpensesService
    {

        public static List<Expense> GetAllExpenses()
        {
            return ExpensesDAL.GetAllExpenses();
        }

        public static Expense GetExpenseByID(int id)
        {
            return ExpensesDAL.GetExpenseByID(id);
        }

        public static List<Expense> GetExpensesByType(int expenseTypeID)
        {
            return ExpensesDAL.GetExpensesByType(expenseTypeID);
        }


            // ================= CREATE =================
            public OperationResult CreateExpense(Expense expense)
            {
                if (expense == null)
                    return OperationResult.Fail("بيانات المصروف غير صالحة");

                if (expense.ExpenseTypeID <= 0)
                    return OperationResult.Fail("نوع المصروف غير صالح");

                if (expense.Amount <= 0)
                    return OperationResult.Fail("المبلغ يجب أن يكون أكبر من صفر");

                if (expense.CreatedByUserID <= 0)
                    return OperationResult.Fail("المستخدم غير صالح");

                if (expense.CashBoxID <= 0)
                    return OperationResult.Fail("الصندوق غير صالح");

                if (expense.ExpenseDate == default)
                    expense.ExpenseDate = DateTime.Now;
            decimal balance =
FinancialTransactionsService
.GetCashBoxBalance
(
    expense.CashBoxID
);

            if (balance < expense.Amount)
            {
                return OperationResult.Fail
                (
                    "لا يوجد رصيد كافٍ في الصندوق"
                );
            }

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                {
                    connection.Open();

                    SqlTransaction transaction = connection.BeginTransaction();

                    try
                    {

                        // 1. Insert Expense
                        int expenseID = ExpensesDAL.Insert(expense, connection, transaction);

                        if (expenseID <= 0)
                            throw new Exception("فشل تسجيل المصروف");

                        expense.ExpenseID = expenseID;

                        // 2. Financial Transaction
                        FinancialTransactionsService financialService = new FinancialTransactionsService();

                        FinancialTransaction ft = new FinancialTransaction
                        {
                            FinancialTransactionTypeID = 5, // Expense
                            Amount = expense.Amount,
                            TransactionDate = expense.ExpenseDate,
                            ReferenceID = expenseID,
                            ReferenceTypeID = 7, // Expense
                            CreatedByUserID = expense.CreatedByUserID,
                            CashBoxID = expense.CashBoxID,
                            Notes = $"Expense #{expenseID}"
                        };

                        var result = financialService.CreateFinancialTransaction(ft, connection, transaction);

                        if (!result.Success)
                            throw new Exception(result.Message);
                    // Audit
                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "Expenses",
                        RecordID = expenseID,
                        ActionType = "Insert",
                        OldValue = null,
                        NewValue = $"تم إنشاء مصروف بقيمة: {expense.Amount}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = expense.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                        return OperationResult.Ok("تم تسجيل المصروف بنجاح");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return OperationResult.Fail("فشل تسجيل المصروف: " + ex.Message);
                    }
                }
            }

            // ================= UPDATE (Reverse + New) =================
            public OperationResult UpdateExpense(Expense updatedExpense)
            {
                if (updatedExpense == null)
                    return OperationResult.Fail("بيانات غير صالحة");

                if (updatedExpense.ExpenseID <= 0)
                    return OperationResult.Fail("معرف المصروف غير صالح");

                if (updatedExpense.Amount <= 0)
                    return OperationResult.Fail("المبلغ يجب أن يكون أكبر من صفر");

                var oldExpense = ExpensesDAL.GetExpenseByID(updatedExpense.ExpenseID);

                if (oldExpense == null)
                    return OperationResult.Fail("المصروف غير موجود");

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                {
                    connection.Open();

                    SqlTransaction transaction = connection.BeginTransaction();

                    try
                    {
                        FinancialTransactionsService financialService = new FinancialTransactionsService();

                        // 1. Reverse OLD Expense
                        Expense reverseExpense = new Expense
                        {
                            ExpenseTypeID = oldExpense.ExpenseTypeID,
                            Amount = -oldExpense.Amount,
                            ExpenseDate = DateTime.Now,
                            Notes = $"Reverse of Expense #{oldExpense.ExpenseID}",
                            CreatedByUserID = updatedExpense.CreatedByUserID,
                            CashBoxID = oldExpense.CashBoxID
                        };

                        int reverseID = ExpensesDAL.Insert(reverseExpense, connection, transaction);

                        if (reverseID <= 0)
                            throw new Exception("فشل عكس المصروف");

                        // 2. Reverse Financial
                        FinancialTransaction reverseFT = new FinancialTransaction
                        {
                            FinancialTransactionTypeID = 5,
                            Amount = -oldExpense.Amount,
                            TransactionDate = DateTime.Now,
                            ReferenceID = oldExpense.ExpenseID,
                            ReferenceTypeID = 7,
                            CreatedByUserID = updatedExpense.CreatedByUserID,
                            CashBoxID = oldExpense.CashBoxID,
                            Notes = $"Reverse Expense #{oldExpense.ExpenseID}"
                        };

                        var reverseResult = financialService.CreateFinancialTransaction(reverseFT, connection, transaction);

                        if (!reverseResult.Success)
                            throw new Exception(reverseResult.Message);

                        // 3. Insert NEW Expense
                        int newID = ExpensesDAL.Insert(updatedExpense, connection, transaction);

                        if (newID <= 0)
                            throw new Exception("فشل تسجيل المصروف الجديد");

                        updatedExpense.ExpenseID = newID;

                        // 4. New Financial
                        FinancialTransaction newFT = new FinancialTransaction
                        {
                            FinancialTransactionTypeID = 5,
                            Amount = updatedExpense.Amount,
                            TransactionDate = updatedExpense.ExpenseDate,
                            ReferenceID = newID,
                            ReferenceTypeID = 7,
                            CreatedByUserID = updatedExpense.CreatedByUserID,
                            CashBoxID = updatedExpense.CashBoxID,
                            Notes = $"Updated Expense #{newID}"
                        };

                        var newResult = financialService.CreateFinancialTransaction(newFT, connection, transaction);

                        if (!newResult.Success)
                            throw new Exception(newResult.Message);

                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "Expenses",
                        RecordID = newID,
                        ActionType = "Update",
                        OldValue = $"المبلغ القديم: {oldExpense.Amount}",
                        NewValue = $"المبلغ الجديد: {updatedExpense.Amount}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = updatedExpense.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                        return OperationResult.Ok("تم تعديل المصروف بنجاح");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return OperationResult.Fail("فشل تعديل المصروف: " + ex.Message);
                    }
                }
            }

            // ================= CANCEL =================
            public OperationResult CancelExpense(int expenseID, int userID)
            {
                if (expenseID <= 0)
                    return OperationResult.Fail("معرف المصروف غير صالح");

                var expense = ExpensesDAL.GetExpenseByID(expenseID);

                if (expense == null)
                    return OperationResult.Fail("المصروف غير موجود");

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                {
                    connection.Open();

                    SqlTransaction transaction = connection.BeginTransaction();

                    try
                    {
                        FinancialTransactionsService financialService = new FinancialTransactionsService();

                        // 1. Reverse Expense
                        Expense reverseExpense = new Expense
                        {
                            ExpenseTypeID = expense.ExpenseTypeID,
                            Amount = -expense.Amount,
                            ExpenseDate = DateTime.Now,
                            Notes = $"Cancel Expense #{expense.ExpenseID}",
                            CreatedByUserID = userID,
                            CashBoxID = expense.CashBoxID
                        };

                        int reverseID = ExpensesDAL.Insert(reverseExpense, connection, transaction);

                        if (reverseID <= 0)
                            throw new Exception("فشل إلغاء المصروف");

                        // 2. Reverse Financial
                        FinancialTransaction reverseFT = new FinancialTransaction
                        {
                            FinancialTransactionTypeID = 5,
                            Amount = -expense.Amount,
                            TransactionDate = DateTime.Now,
                            ReferenceID = expense.ExpenseID,
                            ReferenceTypeID = 7,
                            CreatedByUserID = userID,
                            CashBoxID = expense.CashBoxID,
                            Notes = $"Cancel Expense #{expense.ExpenseID}"
                        };

                        var result = financialService.CreateFinancialTransaction(reverseFT, connection, transaction);

                        if (!result.Success)
                            throw new Exception(result.Message);
                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "Expenses",
                        RecordID = expenseID,
                        ActionType = "Cancel",
                        OldValue = $"المبلغ: {expense.Amount}",
                        NewValue = "تم إلغاء المصروف",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = userID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                        return OperationResult.Ok("تم إلغاء المصروف بنجاح");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return OperationResult.Fail("فشل إلغاء المصروف: " + ex.Message);
                    }
                }
            }
        }
    }


