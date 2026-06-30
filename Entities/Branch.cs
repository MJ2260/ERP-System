using System;


namespace Entities
{
    public class Branch
    {
        public int BranchID { get; set; }

        public string Name { get; set; }

        public string Location { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
