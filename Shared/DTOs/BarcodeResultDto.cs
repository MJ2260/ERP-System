using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class BarcodeResultDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }

        public int VariantID { get; set; }
        public string VariantName { get; set; }

        public int UnitID { get; set; }
        public string UnitName { get; set; }

        public string Barcode { get; set; }

        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
    }
}
