using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class FinancialTransactionType
    {
        public override string ToString()
        {
            return TypeName;
        }
        public int FinancialTransactionTypeID { get; set; }

        public string TypeName { get; set; }

        public int AffectDirection { get; set; }

        public bool RequiresReference { get; set; }
        public bool IsActive { get; set; }
    }
}
