using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class TopDebtCustomerDTO
    {
        public string FullName { get; set; }

        public decimal CurrentDebt { get; set; }
    }
}
