using System;


namespace Entities
{
    public class InstallmentPayment
    {
        public int InstallmentPaymentID { get; set; }
        public int InstallmentPlanID { get; set; }

        public InstallmentPlan InstallmentPlanInfo { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal Amount { get; set; }

        public string Notes { get; set; } // nvarchar → string

        public int CreatedByUserID { get; set; }
        public User CreatedByUserInfo { get; set; }
    }
}
