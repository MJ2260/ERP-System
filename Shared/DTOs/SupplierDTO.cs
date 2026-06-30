using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    // ==============================
    // DTO
    // ==============================

    public class SupplierDTO
    {
        public int SupplierID { get; set; }

        public string SupplierName { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public string Notes { get; set; }

        public bool IsActive { get; set; }

        public string IsActiveText { get; set; }

        public DateTime CreatedDate { get; set; }

        public int CreatedByUserID { get; set; }

        public decimal CurrentBalance { get; set; }

        public DateTime? LastTransactionDate { get; set; }
    }
}
