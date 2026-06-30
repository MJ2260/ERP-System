using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Entities
{
    public class Category
    {
       
            public int CategoryID { get; set; }

            public string CategoryName { get; set; }

            public string Description { get; set; }

            public bool IsActive { get; set; }

            public DateTime CreatedDate { get; set; }

        public override string ToString()
        {
            return CategoryName;
        }

    }
}
