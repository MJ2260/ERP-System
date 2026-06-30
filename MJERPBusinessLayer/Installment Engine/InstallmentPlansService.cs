using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPBusinessLayer.AuditLog_Engine;
using MJERPBusinessLayer.Financial_Engine;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Installment_Engine
{
    public class InstallmentPlansService
    {
        public List<InstallmentPlan> GetAllPlans()
        {
            return InstallmentPlansDAL.GetAllPlans();
        }

        public static InstallmentPlan GetByID(int planID)
        {
            return InstallmentPlansDAL.GetPlanByID(planID);
        }

        public OperationResult CreatePlan(InstallmentPlan plan)
        {
            if (plan == null)
                return OperationResult.Fail("بيانات خطة التقسيط غير صالحة");

            if (plan.CustomerID <= 0)
                return OperationResult.Fail("معرّف العميل غير صالح");

            if (plan.TotalAmount <= 0)
                return OperationResult.Fail("يجب أن يكون المبلغ الإجمالي أكبر من صفر");

            if (plan.CreatedByUserID <= 0)
                return OperationResult.Fail("المستخدم غير صالح");

            // Down Payment Logic
            if (plan.HasDownPayment && plan.DownPayment <= 0)
                return OperationResult.Fail("يجب إدخال قيمة للدفعة الأولى");

            if (!plan.HasDownPayment)
                plan.DownPayment = 0;

            if (plan.DownPayment < 0)
                return OperationResult.Fail("لا يجوز أن تكون قيمة الدفعة الأولى سالبة");

            if (plan.DownPayment > plan.TotalAmount)
                return OperationResult.Fail("لا يجوز أن تتجاوز الدفعة الأولى المبلغ الإجمالي");

            // بالبداية نخلي المتبقي = كامل المبلغ
            plan.RemainingAmount = plan.TotalAmount;

            // إعداد القيم الأساسية
            plan.Status = 1; // Active
            plan.StartDate = DateTime.Now;

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // منع تكرار الخطة
                    if (plan.SalesInvoiceID > 0)
                    {
                        var existingPlans = InstallmentPlansDAL.GetPlansByCustomer(plan.CustomerID);

                        foreach (var p in existingPlans)
                        {
                            if (p.SalesInvoiceID == plan.SalesInvoiceID)
                                return OperationResult.Fail("هذه الفاتورة لديها خطة تقسيط مسبقاً");
                        }
                    }

                    // 1. Insert Plan
                    int planID = InstallmentPlansDAL.Insert(plan, connection, transaction);

                    if (planID <= 0)
                        throw new Exception("تعذر إنشاء خطة التقسيط");

                    plan.InstallmentPlanID = planID;

                    // 🔥 2. إذا أكو دفعة أولى → تعاملها كـ Payment حقيقي
                    if (plan.DownPayment > 0)
                    {
                        // 2.1 Insert Payment
                        InstallmentPayment payment = new InstallmentPayment
                        {
                            InstallmentPlanID = planID,
                            Amount = plan.DownPayment,
                            PaymentDate = DateTime.Now,
                            CreatedByUserID = plan.CreatedByUserID,
                            Notes = "دفعة أولى"
                        };

                        int paymentID = InstallmentPaymentsDAL.Insert(payment, connection, transaction);

                        if (paymentID <= 0)
                            throw new Exception("فشل تسجيل الدفعة الأولى");

                        // 2.2 Update Remaining (Atomic)
                        bool updated = InstallmentPlansDAL.ApplyPayment(planID, plan.DownPayment, connection, transaction);

                        if (!updated)
                            throw new Exception("فشل تحديث المتبقي بعد الدفعة الأولى");

                        // 2.3 Financial Transaction
                        var financialService = new FinancialTransactionsService();

                        FinancialTransaction ft = new FinancialTransaction
                        {
                            FinancialTransactionTypeID = 4,
                            Amount = plan.DownPayment,
                            TransactionDate = DateTime.Now,
                            ReferenceID = paymentID,
                            ReferenceTypeID = 3, // InstallmentPayment ✅
                            CreatedByUserID = plan.CreatedByUserID,
                            CashBoxID = plan.CashBoxID,
                            Notes = "دفعة أولى لخطة تقسيط"
                        };

                        var result = financialService.CreateFinancialTransaction(ft, connection, transaction);

                        if (!result.Success)
                            throw new Exception(result.Message);
                    }

                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "InstallmentPlans",
                        RecordID = planID,
                        ActionType = "Insert",
                        OldValue = null,
                        NewValue = $"إنشاء خطة تقسيط للعميل {plan.CustomerID} بمبلغ {plan.TotalAmount}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = plan.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                    return OperationResult.Ok("تم إنشاء خطة التقسيط بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail("فشل إنشاء خطة التقسيط: " + ex.Message);
                }
            }
        }
        public OperationResult ApplyPayment(int planID, InstallmentPayment installmentPayment)
        {
            if (installmentPayment == null)
                return OperationResult.Fail("بيانات الدفعة غير صالحة");

            if (installmentPayment.Amount <= 0)
                return OperationResult.Fail("قيمة الدفعة غير صالحة");

            InstallmentPlan plan = InstallmentPlansDAL.GetPlanByID(planID);

            if (plan == null)
                return OperationResult.Fail("معرّف خطة التقسيط غير صالح");

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // 1. Insert Payment
                    installmentPayment.InstallmentPlanID = planID;
                    installmentPayment.PaymentDate = DateTime.Now;

                    int paymentID = InstallmentPaymentsDAL.Insert(installmentPayment, connection, transaction);

                    if (paymentID <= 0)
                        throw new Exception("فشل تسجيل الدفعة");

                    // 2. Update Remaining
                    bool success = InstallmentPlansDAL.ApplyPayment(planID, installmentPayment.Amount, connection, transaction);

                    if (!success)
                        throw new Exception("تعذر تنفيذ عملية الدفع أو أن المبلغ يتجاوز المتبقي");

                    // 3. Financial Transaction
                    var financialService = new FinancialTransactionsService();

                    FinancialTransaction ft = new FinancialTransaction
                    {
                        FinancialTransactionTypeID = 4,
                        Amount = installmentPayment.Amount,
                        TransactionDate = DateTime.Now,
                        ReferenceID = paymentID,
                        ReferenceTypeID = 8,
                        CreatedByUserID = installmentPayment.CreatedByUserID,
                        CashBoxID = plan.CashBoxID,
                        Notes = $"دفعة قسط #{paymentID}"
                    };

                    var result = financialService.CreateFinancialTransaction(ft, connection, transaction);

                    if (!result.Success)
                        throw new Exception(result.Message);
                    AuditLogService auditService = new AuditLogService();

                    AuditLog log = new AuditLog
                    {
                        TableName = "InstallmentPayments",
                        RecordID = paymentID,
                        ActionType = "Insert",
                        OldValue = null,
                        NewValue = $"تسديد قسط بمبلغ {installmentPayment.Amount} للخطة #{planID}",
                        ActionDate = DateTime.Now,
                        PerformedByUserID = installmentPayment.CreatedByUserID
                    };

                    var auditResult = auditService.CreateAuditLog(log, connection, transaction);

                    if (!auditResult.Success)
                        throw new Exception(auditResult.Message);

                    transaction.Commit();

                    return OperationResult.Ok("تمت عملية الدفع بنجاح");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return OperationResult.Fail("فشلت عملية الدفع: " + ex.Message);
                }
            }
        }


    }
}
