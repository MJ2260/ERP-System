using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SalesReturnItem
    {
        public int SalesReturnItemID { get; set; }

        public int SalesReturnID { get; set; }
        public SalesReturn SalesReturnInfo { get; set; }

        public int? AdjustmentTypeID { get; set; }


        public int SalesInvoiceItemID { get; set; } 
        public SalesInvoiceItem SalesInvoiceItemInfo { get; set; }

        public int VariantID { get; set; }
        public ProductVariant ProductVariantInfo { get; set; }

        public int UnitID { get; set; }
        public Unit UnitInfo { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }

        public string ConditionStatus { get; set; }
    }
}
