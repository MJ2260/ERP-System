using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class VariantBarcode
    {
        public int ID { get; set; }
        public int VariantID { get; set; }
        public int UnitID { get; set; }
        public string Barcode { get; set; }
    }
}
