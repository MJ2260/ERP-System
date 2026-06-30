using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MJERPBusinessLayer.AI.Models
{
    public class AIExecutionResult
    {
        public bool Success
        {
            get;
            set;
        }

        public DataTable Data
        {
            get;
            set;
        }

        public string ErrorCode
        {
            get;
            set;
        }

        public string ErrorMessage
        {
            get;
            set;
        }

        public object Metadata
        {
            get;
            set;
        }
    }
}
