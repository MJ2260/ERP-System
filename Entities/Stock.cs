

namespace Entities
{
    public class Stock
    {
        public int StockID { get; set; }

        public int VariantID { get; set; }
        public ProductVariant ProductVariantInfo { get; set; }

        public int UnitID { get; set; }
        public Unit UnitInfo { get; set; }

        public int WarehouseID { get; set; }
        public Warehouse WarehouseInfo { get; set; }

        public decimal Quantity { get; set; }
    }
}
