using System;

namespace Entities
{
    public class StockMovement
    {
        public int MovementID { get; set; }
        public int VariantID { get; set; }
        public ProductVariant ProductVariantInfo { get; set; }
        public int WarehouseID { get; set; }
        public Warehouse WarehouseInfo { get; set; }
        public int MovementTypeID { get; set; }
        public MovementType MovementTypeInfo { get; set; }
        public decimal Quantity { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedByUserID { get; set; }
        public User UserInfo { get; set; }

        // الـ int? شغال طبيعي بـ C# 7.3
        public int? ReferenceID { get; set; }
        public int? ReferenceTypeID { get; set; }
        public int? UnitID { get; set; }

        // شلنا علامة الاستفهام من الـ string لأن هو أصلاً يقبل null بالنسخ القديمة
        public string Notes { get; set; }

        public ReferenceType ReferenceTypeInfo { get; set; }
        public Unit UnitInfo { get; set; }
    }
}