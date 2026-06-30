using System;
namespace Entities
{
    public class StockTransferItem
    {
        public int TransferItemID { get; set; }
        public int TransferID { get; set; }
        public StockTransfer StockTransferInfo { get; set; }
        public int VariantID { get; set; }

        public int UnitId { get; set; }
        public ProductVariant VariantInfo { get; set; }
        public  decimal Quantity { get; set; }


    }
}
