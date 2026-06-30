

namespace Entities
{
    public class SalesInvoiceItem
    {
        public int SalesInvoiceItemID { get; set; }

        public int SalesInvoiceID { get; set; }
        public decimal CostPrice { get; set; }
        public SalesInvoice SalesInvoiceInfo { get; set; }

        public int VariantID { get; set; }
        public ProductVariant VariantInfo { get; set; }

        public int UnitID { get; set; }
        public Unit UnitInfo { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal DiscountValue { get; set; }

        public int DiscountType { get; set; }
        public decimal ReturnedQuantity { get; set; }
        public decimal DiscountAmount { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
