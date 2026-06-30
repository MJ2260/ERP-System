using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class VariantUnitPrice
    {
            public int VariantUnitPriceID { get; set; }

            public int VariantID { get; set; }
            public ProductVariant VariantInfo { get; set; }

            public int UnitID { get; set; }
            public Unit UnitInfo { get; set; }

            public decimal PurchasePrice { get; set; }

            public decimal SalePrice { get; set; }

            public bool IsDefault { get; set; }

            public DateTime CreatedDate { get; set; }

            public int CreatedByUserID { get; set; }
            public User CreatedByUserInfo { get; set; }
        }
}
