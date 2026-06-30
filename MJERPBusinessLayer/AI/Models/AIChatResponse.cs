using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MJERPBusinessLayer.AI.Models
{
    public class AIChatResponse
    {
        public bool Success
        {
            get;
            set;
        }

        public string Message
        {
            get;
            set;
        }

        public bool RequiresClarification
        {
            get;
            set;
        }

        public List<string> Suggestions
        {
            get;
            set;
        } = new List<string>();

        public string ErrorCode
        {
            get;
            set;
        }
    }
}
