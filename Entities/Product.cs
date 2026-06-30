using System;
using System.Xml.Linq;


namespace Entities
{
    public class Product
    {
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public int CategoryID { get; set; }

        public Category CategoryInfo { get; set; }

        public int BaseUnitID { get; set; }

        public Unit UnitInfo { get; set; }
        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public int CreatedByUserID { get; set; }
        public User CreatedByUserInfo { get; set; }

        public override string ToString()
        {
            return ProductName;
        }
    }
}
