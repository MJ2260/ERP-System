using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using Shared.DTOs;

namespace MJERPDataLayer
{
    public  class VariantBarcodesDAL
    {
        public static void DeleteByVariantID(int variantId, SqlConnection conn, SqlTransaction trans)
        {
            string query = "DELETE FROM VariantBarcodes WHERE VariantID = @VariantID";

            using (SqlCommand cmd = new SqlCommand(query, conn, trans))
            {
                cmd.Parameters.AddWithValue("@VariantID", variantId);
                cmd.ExecuteNonQuery();
            }
        }
        public static BarcodeResultDto GetByBarcodeBay(string barcode)
        {
            BarcodeResultDto result = null;

            using (SqlConnection conn = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetPurchaseItemByBarcode", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Barcode", barcode);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result = new BarcodeResultDto
                            {
                                ProductID = Convert.ToInt32(reader["ProductID"]),
                                ProductName = reader["ProductName"].ToString(),

                                VariantID = Convert.ToInt32(reader["VariantID"]),
                                VariantName = reader["VariantName"].ToString(),

                                UnitID = Convert.ToInt32(reader["UnitID"]),
                                UnitName = reader["UnitName"].ToString(),

                                Barcode = reader["Barcode"].ToString(),

                                PurchasePrice = Convert.ToDecimal(reader["PurchasePrice"]),
                                SalePrice = Convert.ToDecimal(reader["SalePrice"])
                            };
                        }
                    }
                }
            }

            return result;
        }
        public static bool VariantUnitExists(int variantId, int unitId)
        {
            string query = @"SELECT COUNT(1)
                     FROM VariantBarcodes
                     WHERE VariantID = @VariantID
                     AND UnitID = @UnitID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@VariantID", variantId);
                    cmd.Parameters.AddWithValue("@UnitID", unitId);

                    connection.Open();

                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;
                }
            }
        }
        public static bool GetByBarcode(
      string barcode,
      ref int variantID,
      ref int unitID,
      ref string productName,
      ref decimal price,ref string unitName)
        {
            using (SqlConnection con = new SqlConnection(clsDataSettings.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("GetVariantByBarcode", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Barcode", SqlDbType.NVarChar, 100).Value = barcode;

                con.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        variantID = (int)reader["VariantID"];
                        unitID = (int)reader["UnitID"];
                        unitName = (string)reader["UnitName"];
                        productName = reader["VariantName"].ToString();
                        price = Convert.ToDecimal(reader["SalePrice"]);

                        return true;
                    }
                }
            }

            return false;
        }

        public static bool GetByName(
      string productName,
      ref int variantID,
      ref int unitID,
      ref decimal price,
      ref string barcode)
        {
            using (SqlConnection con = new SqlConnection(clsDataSettings.ConnectionString))
            {
                string query = @"
        SELECT TOP 1
            pv.VariantID,
            vb.UnitID,
            pv.VariantName,
            vup.SalePrice,
            vb.Barcode
        FROM Products p
        INNER JOIN ProductVariants pv 
            ON p.ProductID = pv.ProductID

        LEFT JOIN VariantBarcodes vb 
            ON pv.VariantID = vb.VariantID

        INNER JOIN VariantUnitPrices vup 
            ON pv.VariantID = vup.VariantID
            AND vb.UnitID = vup.UnitID   -- 🔥 أهم شي

        WHERE p.ProductName LIKE '%' + @ProductName + '%'
        ";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 100).Value = productName;

                con.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        variantID = (int)reader["VariantID"];
                        unitID = reader["UnitID"] == DBNull.Value ? 0 : (int)reader["UnitID"];

                        price = Convert.ToDecimal(reader["SalePrice"]);
                        barcode = reader["Barcode"]?.ToString();

                        return true;
                    }
                }
            }

            return false;
        }
        // ================= MAP =================
        private static VariantBarcode Map(SqlDataReader reader)
            {
                return new VariantBarcode
                {
                    ID = (int)reader["ID"],
                    VariantID = (int)reader["VariantID"],
                    UnitID = (int)reader["UnitID"],
                    Barcode = (string)reader["Barcode"]
                };
            }

        // ================= INSERT (Transaction) =================

        public static int Insert(VariantBarcode barcode)
        {
            string query = @"INSERT INTO VariantBarcodes
        (VariantID, UnitID, Barcode)
        VALUES (@VariantID, @UnitID, @Barcode);
        SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@VariantID", barcode.VariantID);
                    cmd.Parameters.AddWithValue("@UnitID", barcode.UnitID);
                    cmd.Parameters.AddWithValue("@Barcode", barcode.Barcode);

                    connection.Open();

                    object result = cmd.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }
        public static int Insert(VariantBarcode barcode, SqlConnection connection, SqlTransaction transaction)
            {
                string query = @"INSERT INTO VariantBarcodes
            (VariantID, UnitID, Barcode)
            VALUES (@VariantID, @UnitID, @Barcode);
            SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@VariantID", barcode.VariantID);
                    cmd.Parameters.AddWithValue("@UnitID", barcode.UnitID);
                    cmd.Parameters.AddWithValue("@Barcode", barcode.Barcode);

                    object result = cmd.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }

            // ================= GET BY VARIANT =================
            public static List<VariantBarcode> GetByVariantID(int variantID)
            {
                List<VariantBarcode> list = new List<VariantBarcode>();

                string query = @"SELECT * FROM VariantBarcodes
                             WHERE VariantID = @VariantID";

                using (SqlConnection conn = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@VariantID", variantID);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(Map(reader));
                        }
                    }
                }

                return list;
            }

            // ================= GET BY BARCODE =================
            public static VariantBarcode GetByBarcode(string barcode)
            {
                VariantBarcode result = null;

                string query = @"SELECT * FROM VariantBarcodes
                             WHERE Barcode = @Barcode";

                using (SqlConnection conn = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Barcode", barcode);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            result = Map(reader);
                    }
                }

                return result;
            }

            // ================= DELETE =================
            public static bool Delete(int id, SqlConnection connection, SqlTransaction transaction)
            {
                string query = @"DELETE FROM VariantBarcodes
                             WHERE ID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@ID", id);

                    int rows = cmd.ExecuteNonQuery();

                    return rows > 0;
                }
            }

            // ================= EXISTS =================
            public static bool BarcodeExists(string barcode)
            {
                string query = @"SELECT 1 FROM VariantBarcodes
                             WHERE Barcode = @Barcode";

                using (SqlConnection conn = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Barcode", barcode);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    return result != null;
                }
            }
        
    }
}

