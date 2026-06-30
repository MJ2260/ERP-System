using System;


namespace Entities
{
    public class InstallmentPlan
    {
        public int CashBoxID { get; set; }
        public int InstallmentPlanID { get; set; }
        public int SalesInvoiceID { get; set; }
        public SalesInvoice SalesInvoiceInfo { get; set; }
        public int CustomerID { get; set; }
        public Customer CustomerInfo { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal DownPayment { get; set; }
        public decimal RemainingAmount { get; set; }
        public decimal MonthlyAmount { get; set; }

        public DateTime StartDate { get; set; }

        public int Status { get; set; } // 1=Active, 2=Completed, 3=Cancelled
        public bool HasDownPayment { get; set; }
        public int CreatedByUserID { get; set; }
        public User CreatedByUserInfo { get; set; }
    }
}
