using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class CustomerDTO
    {
        // 🔒 Hidden

        public int CustomerID { get; set; }

        // 👀 Visible

        public string FullName { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        // 💰 Debt

        public decimal CurrentDebt { get; set; }

        // 🕒 Last Transaction

        public DateTime? LastTransactionDate { get; set; }
    }
}
