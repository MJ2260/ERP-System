using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Shared.DTOs
{
    public class VariantGridDto
    {
        public int VariantID { get; set; }   
        public int UnitID { get; set; }
        public string UnitName { get; set; }
        public string ProductVName { get; set; }

      
        public decimal Price { get; set; }
        public string Barcode { get; set; }

        public override string ToString()
        {
            return ProductVName ;
        }
    }
}
