using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class SalesInvoice
    {
        public int SalesInvoiceID { get; set; }

        public string InvoiceNumber { get; set; }

        public int CustomerID { get; set; }
        public Customer CustomerInfo { get; set; }

        public int WarehouseID { get; set; }
        public Warehouse WarehouseInfo { get; set; }
        public DateTime InvoiceDate { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal InvoiceDiscountValue { get; set; }

        public int InvoiceDiscountType { get; set; }

        public decimal InvoiceDiscountAmount { get; set; }

        public string Notes { get; set; }

        public int CreatedByUserID { get; set; }
        public User CreatedByUserInfo { get; set; }

        public int BranchID { get; set; }
        public Branch BranchInfo { get; set; }  

        public int PaymentTypeID { get; set; }
        public PaymentType PaymentTypeInfo { get; set; }
        
        public int StatusID { get; set; }
        public InvoiceStatus StatusInfo { get; set; }
        public DateTime CreatedDate { get; set; }

        public int CashBoxID { get; set; }
        public CashBox CashBoxInfo { get; set; }

        // Navigation
        public List<SalesInvoiceItem> Items { get; set; } = new List<SalesInvoiceItem>();
    }
}

