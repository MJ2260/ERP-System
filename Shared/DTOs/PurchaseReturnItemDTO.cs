using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class PurchaseReturnItemDTO
    {
        public int PurchaseInvoiceItemID { get; set; }
        public int VariantID { get; set; }
        public int UnitID { get; set; }
        public string ProductName { get; set; }
        public decimal PurchasedQuantity { get; set; }
        public decimal ReturnedQuantity { get; set; }
        public decimal RemainingQuantity { get; set; }
        public decimal StockQuantity { get; set; } // 🔥 مهم
        public decimal UnitPrice { get; set; }
    }
}
