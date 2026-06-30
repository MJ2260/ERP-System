using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.DTOs;

namespace MJERPDataLayer
{
    public   class clsVariantDisassemblyDetailsDAL
    {
        

        public static BarcodeScanResultDTO GetDetailsByBarcode(string barcode)
        {
            BarcodeScanResultDTO dto = null;

            // استعلام مباشر يربط جدول الباركودات مع الأصناف والمنتجات بالملي
            string query = @"
                SELECT TOP 1 
                    b.VariantID, 
                    b.UnitID AS ScannedUnitID,
                    v.ProductID, 
                    p.CategoryID
                FROM VariantBarcodes b
                INNER JOIN ProductVariants v ON b.VariantID = v.VariantID
                INNER JOIN Products p ON v.ProductID = p.ProductID
                WHERE b.Barcode = @Barcode";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Barcode", barcode);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dto = new BarcodeScanResultDTO
                            {
                                VariantID = Convert.ToInt32(reader["VariantID"]),
                                ScannedUnitID = Convert.ToInt32(reader["ScannedUnitID"]),
                                ProductID = Convert.ToInt32(reader["ProductID"]),
                                CategoryID = Convert.ToInt32(reader["CategoryID"])
                            };
                        }
                    }
                }
            }
            return dto;
        }
    }
}
