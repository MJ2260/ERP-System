using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SalesReturn
    {
        public int SalesReturnID { get; set; }

        public int SalesInvoiceID { get; set; }
        public int CashBox { get; set; }

        public SalesInvoice SalesInvoiceInfo { get; set; }

        public DateTime ReturnDate { get; set; }

        public decimal TotalReturnAmount { get; set; }

        public string Notes { get; set; }

        public int CreatedByUserID { get; set; }
        public User CreatedByUserInfo { get; set; }

        // Navigation
        public List<SalesReturnItem> Items { get; set; }
    }
}
