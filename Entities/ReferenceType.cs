using System;


namespace Entities
{
    public class ReferenceType
    {
        public int ReferenceTypeID { get; set; }
        public string TypeName { get; set; }
        public string SourceTable { get; set; }
        public bool IsActive { get; set; }

    }
}
