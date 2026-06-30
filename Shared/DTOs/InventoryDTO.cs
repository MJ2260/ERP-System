using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class InventoryDTO
    {
        // 🔒 IDs
        public int WarehouseID { get; set; }
        public int ProductID { get; set; }
        public int VariantID { get; set; }
        public int CategoryID { get; set; }
        public int UnitID { get; set; }

        // 👀 Display Data
        public string WarehouseName { get; set; }

        public string ProductName { get; set; }

        public string VariantName { get; set; }

        public string CategoryName { get; set; }

        public string UnitName { get; set; }

        public string Barcode { get; set; }

        // 📦 Stock
        public decimal Quantity { get; set; }

        // 💰 Prices
        public decimal SalePrice { get; set; }
        public bool IsActive { get; set; }
        public decimal PurchasePrice { get; set; }
    }
}
