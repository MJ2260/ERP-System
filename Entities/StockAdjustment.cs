using System;
using System.Collections.Generic;


namespace Entities
{
    public class StockAdjustment
    {
        public int AdjustmentID { get; set; }

        public int WarehouseID { get; set; }

        public DateTime AdjustmentDate { get; set; }

        public int CreatedByUserID { get; set; }

        public int AdjustmentTypeID { get; set; }

        public int MovementTypeID { get; set; }
        // Navigation (اختياري)
        public List<StockAdjustmentItem> Items { get; set; } = new List<StockAdjustmentItem>();
     
        public Warehouse WarehouseInfo { get; set; }
        public bool AffectStock
        { get; set; } = true;



        public User CreatedByUserInfo { get; set; }
    }
}
