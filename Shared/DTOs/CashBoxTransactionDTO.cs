using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class CashBoxTransactionDTO
    {
        // أعمدة مخفية (Hidden)
        public int CashBoxID { get; set; }
        public int? FinancialTransactionID { get; set; } // Nullable لأن في حالة "الكل" قد لا يوجد معرف حركة
        public int? ReferenceID { get; set; }

        // أعمدة ظاهرة (Visible)
        public string CashBoxName { get; set; }      // اسم الصندوق
        public string TransactionType { get; set; }  // نوع الحركة
        public decimal Amount { get; set; }          // المبلغ / الرصيد
        public DateTime? TransactionDate { get; set; } // التاريخ
        public string UserName { get; set; }         // المستخدم
        public string Notes { get; set; }            // الملاحظات

        public bool IsActive { get; set; }           // حالة الصندوق
    }
}
