using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Entities
{
    public class Unit
    {
        public int UnitID { get; set; }

        public string UnitName { get; set; }

        public string UnitSymbol { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public override string ToString()
        {
            return UnitName;
        }
    }
}
