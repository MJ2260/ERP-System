using System;
using System.Collections.Generic;


namespace Entities
{
    public class PurchaseInvoice
    {
        public int PurchaseInvoiceID { get; set; }

        public string InvoiceNumber { get; set; }

        public int SupplierID { get; set; }
        public Supplier SupplierInfo { get; set; }

        public DateTime InvoiceDate { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }

        public decimal RemainingAmount { get; set; }
        public string Notes { get; set; }

        public int CreatedByUserID { get; set; }
        public User CreatedByUserInfo { get; set; }

        public int WarehouseID { get; set; }
        public Warehouse WarehouseInfo { get; set; }

        public int CashBoxID { get; set; }
        public CashBox CashBoxInfo { get; set; }

        public int BranchID { get; set; }
        public Branch BranchInfo { get; set; }

        public int PaymentTypeID { get; set; }
        public PaymentType PaymentTypeInfo { get; set; }

        // Navigation Property
        public List<PurchaseInvoiceItem> Items { get; set; }

    }
}
