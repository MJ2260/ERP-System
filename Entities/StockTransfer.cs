using System;
using System.Collections.Generic;


namespace Entities
{
    public class StockTransfer
    {
        public int TransferID { get; set; }
        public int FromWarehouseID { get; set; }
        public Warehouse FromWarehouseInfo { get; set; }

        public int ToWarehouseID { get; set; }
        public Warehouse ToWarehouseInfo { get; set; }

        public DateTime TransferDate { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }
        public User CreatedByUserInfo { get; set; }
        public List<StockTransferItem> Items { get; set; }

    }
}
