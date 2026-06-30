using System;


namespace Entities
{
    public class StockAdjustmentItem
    {
        public int AdjustmentItemID { get; set; }

        public int AdjustmentID { get; set; }

        public int UnitID { get; set; }
        public Unit UnitInfo { get; set; }
        public int VariantID { get; set; }

        public decimal QuantityDifference { get; set; }

        public string Notes { get; set; }
   
        public StockAdjustment AdjustmentInfo { get; set; }

        public ProductVariant VariantInfo { get; set; }
   

      


    }
}
