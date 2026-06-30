using System;


namespace Entities
{
    public class MovementType
    {
        public int MovementTypeID {  get; set; }

        public string TypeName { get; set; }
        public int AffectDirection { get; set; }
        public bool IsActive { get; set; }

    }
}
