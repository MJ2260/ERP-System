using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class BarcodeScanResultDTO
    {  
        public int VariantID { get; set; }
            public int ProductID { get; set; }
            public int CategoryID { get; set; }
            public int ScannedUnitID { get; set; } // الوحدة مالت الباركود المضروب
        
    }
}
