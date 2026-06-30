using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class UnitConversion
    {
        public int ConversionID { get; set; }

        public int ProductID { get; set; }
        public Product ProductInfo { get; set; }
        public int UnitID { get; set; }
        public Unit UnitInfo { get; set; }

        public decimal ConversionFactor { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public int CreatedByUserID { get; set; }
        public User UserInfo { get; set; }
    }
}
