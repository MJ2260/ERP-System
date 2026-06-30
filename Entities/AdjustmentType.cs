using System;


namespace Entities
{
    public class AdjustmentType
    {
        public int AdjustmentTypeID { get; set; }

        public string TypeName { get; set; }

        public bool IsActive { get; set; }
        public override string ToString()
        {
            return TypeName;    
        }
    }
}
