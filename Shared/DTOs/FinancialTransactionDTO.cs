using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class FinancialTransactionDTO
        {
            // 🔒 IDs

            public int FinancialTransactionID { get; set; }

            public int FinancialTransactionTypeID { get; set; }

            public int CashBoxID { get; set; }

            public int UserID { get; set; }

            public int? ReferenceID { get; set; }

            public int? CustomerID { get; set; }

            // 👀 Display

            public string TypeName { get; set; }

            public decimal Amount { get; set; }

            public string CashBoxName { get; set; }

            public string Username { get; set; }

            public DateTime TransactionDate { get; set; }

            public string Notes { get; set; }

            // 🔥 Direction

            public int AffectDirection { get; set; }
        }
    
}
