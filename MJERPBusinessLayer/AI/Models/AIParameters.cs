using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MJERPBusinessLayer.AI.Models
{
    public class AIParameters
    {
        public DateTime? FromDate
        {
            get;
            set;
        }

        public DateTime? ToDate
        {
            get;
            set;
        }

        public string Name
        {
            get;
            set;
        }

        public string EntityType
        {
            get;
            set;
        }
    }
}
