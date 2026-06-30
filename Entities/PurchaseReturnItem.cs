using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class PurchaseReturnItem
    {
        public int PurchaseReturnItemID { get; set; }
        public int PurchaseInvoiceItemID { get; set; }
        public PurchaseInvoiceItem PurchaseInvoiceItemInfo { get; set; }
        public int PurchaseReturnID { get; set; }
        public PurchaseReturn PurchaseReturnInfo { get; set; }

        public int VariantID { get; set; }
        public ProductVariant ProductVariantInfo { get; set; }

        public int UnitID { get; set; }

        public Unit UnitInfo { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }

    }
}
