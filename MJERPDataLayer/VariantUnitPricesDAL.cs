using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;


namespace MJERPDataLayer
{
    public class VariantUnitPricesDAL
    {
        public static void DisableAllPrices(int variantId, int unitId, SqlConnection conn, SqlTransaction tran)
        {
            string query = @"UPDATE VariantUnitPrices
                     SET IsDefault = 0
                     WHERE VariantID = @VariantID AND UnitID = @UnitID";

            using (SqlCommand cmd = new SqlCommand(query, conn, tran))
            {
                cmd.Parameters.AddWithValue("@VariantID", variantId);
                cmd.Parameters.AddWithValue("@UnitID", unitId);
                cmd.ExecuteNonQuery();
            }
        }

        private static VariantUnitPrice MapPrice(SqlDataReader reader)
        {
            return new VariantUnitPrice
            {
                VariantUnitPriceID = (int)reader["VariantUnitPriceID"],
                VariantID = (int)reader["VariantID"],
                UnitID = (int)reader["UnitID"],
                PurchasePrice = (decimal)reader["PurchasePrice"],
                SalePrice = (decimal)reader["SalePrice"],
                IsDefault = (bool)reader["IsDefault"],
                CreatedDate = (DateTime)reader["CreatedDate"],
                CreatedByUserID = (int)reader["CreatedByUserID"]
            };
        }

        public static VariantUnitPrice GetDefaultPrice(int variantId, int unitId, SqlConnection conn, SqlTransaction tran)
        {
            string query = @"SELECT TOP 1 *
                     FROM VariantUnitPrices
                     WHERE VariantID = @VariantID
                     AND UnitID = @UnitID
                     AND IsDefault = 1";

            using (SqlCommand cmd = new SqlCommand(query, conn, tran))
            {
                cmd.Parameters.AddWithValue("@VariantID", variantId);
                cmd.Parameters.AddWithValue("@UnitID", unitId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new VariantUnitPrice
                        {
                            VariantUnitPriceID = Convert.ToInt32(reader["VariantUnitPriceID"]),
                            VariantID = Convert.ToInt32(reader["VariantID"]),
                            UnitID = Convert.ToInt32(reader["UnitID"]),
                            PurchasePrice = Convert.ToDecimal(reader["PurchasePrice"]),
                            SalePrice = Convert.ToDecimal(reader["SalePrice"]),
                            IsDefault = Convert.ToBoolean(reader["IsDefault"]),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"])
                        };
                    }
                }
            }

            return null;
        }
        public static List<VariantUnitPrice> GetPricesByVariantID(int variantID)
        {
            List<VariantUnitPrice> prices = new List<VariantUnitPrice>();

            string query = @"SELECT * 
                     FROM VariantUnitPrices
                     WHERE VariantID = @VariantID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantID", variantID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        prices.Add(MapPrice(reader));
                    }
                }
            }

            return prices;
        }
        public static VariantUnitPrice GetPrice(int variantID, int unitID)
        {
            VariantUnitPrice price = null;

            string query = @"SELECT TOP 1 *
FROM VariantUnitPrices
WHERE VariantID = @VariantID
AND UnitID = @UnitID
AND IsDefault = 1
ORDER BY CreatedDate DESC";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantID", variantID);
                command.Parameters.AddWithValue("@UnitID", unitID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        price = MapPrice(reader);
                }
            }

            return price;
        }
        public static int Insert(VariantUnitPrice price, SqlConnection conn, SqlTransaction tran)
        {
            string query = @"INSERT INTO VariantUnitPrices
    (VariantID, UnitID, PurchasePrice, SalePrice, IsDefault, CreatedDate, CreatedByUserID)
    VALUES
    (@VariantID, @UnitID, @PurchasePrice, @SalePrice, 1, GETDATE(), @UserID);

    SELECT SCOPE_IDENTITY();";

            using (SqlCommand cmd = new SqlCommand(query, conn, tran))
            {
                cmd.Parameters.AddWithValue("@VariantID", price.VariantID);
                cmd.Parameters.AddWithValue("@UnitID", price.UnitID);
                cmd.Parameters.AddWithValue("@PurchasePrice", price.PurchasePrice);
                cmd.Parameters.AddWithValue("@SalePrice", price.SalePrice);
                cmd.Parameters.AddWithValue("@UserID", price.CreatedByUserID);

                object result = cmd.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
        public static bool PriceExists(int variantID, int unitID)
        {
            string query = @"SELECT 1
                     FROM VariantUnitPrices
                     WHERE VariantID = @VariantID
                     AND UnitID = @UnitID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantID", variantID);
                command.Parameters.AddWithValue("@UnitID", unitID);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }
        public static int Insert(VariantUnitPrice price)
        {
            string query = @"INSERT INTO VariantUnitPrices
            (VariantID, UnitID, PurchasePrice, SalePrice, IsActive, CreatedDate, CreatedByUserID)
            VALUES
            (@VariantID, @UnitID, @PurchasePrice, @SalePrice, @IsActive, @CreatedDate, @CreatedByUserID);
            SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantID", price.VariantID);
                command.Parameters.AddWithValue("@UnitID", price.UnitID);
                command.Parameters.AddWithValue("@PurchasePrice", price.PurchasePrice);
                command.Parameters.AddWithValue("@SalePrice", price.SalePrice);
                command.Parameters.AddWithValue("@IsActive", price.IsDefault);
                command.Parameters.AddWithValue("@CreatedDate", price.CreatedDate);
                command.Parameters.AddWithValue("@CreatedByUserID", price.CreatedByUserID);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int id))
                    return id;

                return -1;
            }
        }
        public static bool Update(VariantUnitPrice price)
        {
            string query = @"UPDATE VariantUnitPrices
                     SET PurchasePrice = @PurchasePrice,
                         SalePrice = @SalePrice
                     WHERE VariantUnitPriceID = @VariantUnitPriceID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantUnitPriceID", price.VariantUnitPriceID);
                command.Parameters.AddWithValue("@PurchasePrice", price.PurchasePrice);
                command.Parameters.AddWithValue("@SalePrice", price.SalePrice);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static bool SetPriceActiveStatus(int priceID, bool isActive)
        {
            string query = @"UPDATE VariantUnitPrices
                     SET IsActive = @IsActive
                     WHERE VariantUnitPriceID = @VariantUnitPriceID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantUnitPriceID", priceID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
    }
}
