using System;


namespace MJERPBusinessLayer.Core.DTOs
{
    public class CustomerPaymentDto
    {
        public int CustomerID { get; set; }
        public bool AllowOverPayment { get; set; }
        public decimal Amount { get; set; }

        public int CashBoxID { get; set; }

        public int CreatedByUserID { get; set; }

        public string Notes { get; set; } // اختياري
    }
}
