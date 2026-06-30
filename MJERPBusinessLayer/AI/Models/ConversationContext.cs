using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MJERPBusinessLayer.AI.Models
{
    public class ConversationContext
    {
        public string LastAction
        {
            get;
            set;
        }

        public AIParameters LastParameters
        {
            get;
            set;
        }

        public string LastEntityName
        {
            get;
            set;
        }

        public string LastEntityType
        {
            get;
            set;
        }
    }
}
