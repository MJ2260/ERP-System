using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class PurchaseReturn
    {
        public int PurchaseReturnID { get; set; }

        public int PurchaseInvoiceID { get; set; }

        public PurchaseInvoice PurchaseInvoiceInfo { get; set; }

        public DateTime ReturnDate { get; set; }

        public decimal TotalReturnAmount { get; set; }

        public int CashBoxID { get; set; }
        public string Notes { get; set; }

        public int CreatedByUserID { get; set; }
        public User CreatedByUserInfo { get; set; }

        // Navigation
        public List<PurchaseReturnItem> Items { get; set; }
    }
}
