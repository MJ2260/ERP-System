using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class BranchWarehouse
    {
        public int BranchID { get; set; }
        public int WarehouseID { get; set; }

        public Branch BranchInfo { get; set; }
        public Warehouse WarehouseInfo { get; set; }
    }
}

