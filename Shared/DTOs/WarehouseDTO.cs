using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class WarehouseDTO
    {
        public int WarehouseID { get; set; }
        public string WarehouseName { get; set; }

      
        public override string ToString()
        {
            return WarehouseName;
        }
    }
}
