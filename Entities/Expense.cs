using System;


namespace Entities
{
    public class Expense
    {
        public int ExpenseID { get; set; }
        public int ExpenseTypeID { get; set; }
        public ExpenseType ExpenseTypeInfo { get; set; } 
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Notes { get; set; } 
        public int CreatedByUserID { get; set; }

        public int CashBoxID {  get; set; }
        public User CreatedByUserInfo { get; set; }
    }
}
