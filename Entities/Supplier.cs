using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Supplier
    {
            public int SupplierID { get; set; }

            public string SupplierName { get; set; }

            public string Phone { get; set; }

            public string Address { get; set; }

            public string Notes { get; set; }

            public bool IsActive { get; set; }

            public DateTime CreatedDate { get; set; }

            public int CreatedByUserID { get; set; }
            public User CreatedByUserInfo { get; set; }

        public override string ToString()
        {
            return SupplierName;
        }

    }
}
