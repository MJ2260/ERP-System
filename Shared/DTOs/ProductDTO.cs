using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class ProductDTO
    {
        public int UnitID { get; set; }
        public int ProductID { get; set; }
        public int VariantID { get; set; }
        public int CategoryID { get; set; }
        public string Barcode { get; set; }


        public string ProductName { get; set; }
        public string VariantName { get; set; }
        public string CategoryName { get; set; }

        public string UnitName { get; set; }

        public decimal Quantity { get; set; }

        public decimal SalePrice { get; set; }
        public decimal PurchasePrice { get; set; }

        public decimal SoldQuantity { get; set; }

        public string Status { get; set; }
    }
}
