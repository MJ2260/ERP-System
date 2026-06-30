using System;


namespace Entities
{
    public class FinancialTransaction
   {
            public int FinancialTransactionID { get; set; }

            public int CashBoxID { get; set; }

            public DateTime TransactionDate { get; set; }

            public decimal Amount { get; set; }

            public int? ReferenceID { get; set; }

            public int? ReferenceTypeID { get; set; }

            public string Notes { get; set; }

            public int CreatedByUserID { get; set; }
        public int? CustomerID { get; set; } 
        public int FinancialTransactionTypeID { get; set; }
        }
    }

