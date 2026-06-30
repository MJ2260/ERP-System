using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class SalesReturnItemDTO
    {
        public int SalesInvoiceItemID { get; set; }

        public int VariantID { get; set; }

        public int UnitID { get; set; }

        public string ProductName { get; set; }

        public decimal SoldQuantity { get; set; }

        public decimal ReturnedQuantity { get; set; }

        public decimal RemainingQuantity { get; set; }

        public decimal UnitPrice { get; set; }
    }
}
