using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class CashBox
    {
        public int CashBoxID { get; set; }

        public string CashBoxName { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public override string ToString()
        {
            return CashBoxName;
        }
    }
}
