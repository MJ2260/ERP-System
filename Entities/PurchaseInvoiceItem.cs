using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class PurchaseInvoiceItem
    {
        public int PurchaseInvoiceItemID { get; set; }

        public int PurchaseInvoiceID { get; set; }
        public PurchaseInvoice PurchaseInvoiceInfo { get; set; }

        public int VariantID { get; set; }
        public ProductVariant VariantInfo { get; set; }

        public int UnitID { get; set; }
        public Unit UnitInfo { get; set; }
        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal SalePrice { get; set; }   


        public decimal TotalPrice { get; set; }
    }
}
