using System;
using System.Collections.Generic;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Installment_Engine
{
    public class InstallmentPaymentsService
    {
            // ================= GET ALL =================
            public static List<InstallmentPayment> GetAllPayments()
            {
                return InstallmentPaymentsDAL.GetAllPayments();
            }

            // ================= GET BY ID =================
            public static InstallmentPayment GetPaymentByID(int paymentID)
            {
                if (paymentID <= 0)
                    return null;

                return InstallmentPaymentsDAL.GetPaymentByID(paymentID);
            }

            // ================= GET BY PLAN =================
            public static List<InstallmentPayment> GetPaymentsByPlan(int planID)
            {
                if (planID <= 0)
                    return new List<InstallmentPayment>();

                return InstallmentPaymentsDAL.GetPaymentsByPlan(planID);
            }
        
    }
}

