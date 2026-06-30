using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class CashBoxBalanceDTO
    {
        public int CashBoxID { get; set; }

        public string CashBoxName { get; set; }

        public decimal CurrentBalance { get; set; }
    }
}
