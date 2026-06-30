using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public  class Warehouse
    {
        public int WarehouseID { get; set; }

        public string WarehouseName { get; set; }

        public string Location { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

      
    }
}
