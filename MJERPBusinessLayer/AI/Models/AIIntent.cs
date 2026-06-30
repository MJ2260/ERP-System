using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MJERPBusinessLayer.AI.Models
{
    public class AIIntent
    {
        public bool Supported
        {
            get;
            set;
        }

        public string Action
        {
            get;
            set;
        }

        public double Confidence
        {
            get;
            set;
        }

        public AIParameters Parameters
        {
            get;
            set;
        } = new AIParameters();

        public List<string> MissingParameters
        {
            get;
            set;
        } = new List<string>();

        public string Reason
        {
            get;
            set;
        }
    }
}
