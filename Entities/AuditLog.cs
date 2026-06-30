using System;

namespace Entities
{
    public class AuditLog
    {
        public int AuditLogID { get; set; }
        public string TableName { get; set; }
        public int RecordID { get; set; }
        public string ActionType { get; set; } // Insert, Update, Delete
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public DateTime ActionDate { get; set; }
        public int PerformedByUserID { get; set; }
    }
}
