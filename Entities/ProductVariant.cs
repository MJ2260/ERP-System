using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Entities
{
    public class ProductVariant
    {
        public int VariantID { get; set; }

        public int ProductID { get; set; }

        public override string ToString()
        {
            return VariantName;
        }

        public string VariantName { get; set; }

        public string SKU { get; set; }

        public string Barcode { get; set; }

        public bool IsActive { get; set; }
        public List<VariantBarcode> Barcodes { get; set; }

        public DateTime CreatedDate { get; set; }

        public int UnitID { get; set; }
        public Unit UnitInfo { get; set; }

        public int CreatedByUserID { get; set; }

        public Product ProductInfo { get; set; }

        public User CreatedByUserInfo { get; set; }
    }
}
