using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;

namespace MJERPDataLayer
{
    public class StockDAL
    {

        // ===============================
        // GetStock (النسخة العادية)
        // ===============================
        public static Stock GetStock(
    int variantId,
    int unitId,
    int warehouseId)
        {
            Stock stock = null;

            string query = @"SELECT * FROM Stock
                 WHERE VariantID = @VariantID
                 AND UnitID = @UnitID
                 AND WarehouseID = @WarehouseID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantID", variantId);
                command.Parameters.AddWithValue("@WarehouseID", warehouseId);
                command.Parameters.AddWithValue(
    "@UnitID",
    unitId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        stock = new Stock
                        {
                            StockID = (int)reader["StockID"],
                            VariantID = (int)reader["VariantID"],
                            WarehouseID = (int)reader["WarehouseID"],
                            UnitID =
(int)reader["UnitID"],
                            Quantity = (decimal)reader["Quantity"]
                        };
                    }
                }
            }

            return stock;
        }


        // ===============================
        // GetStock (داخل Transaction)
        // ===============================
        public static Stock GetStock(
            int variantId,
    int unitId,
    int warehouseId,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            Stock stock = null;
            string query = @"SELECT * FROM Stock
                 WHERE VariantID = @VariantID
                 AND UnitID = @UnitID
                 AND WarehouseID = @WarehouseID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@VariantID", variantId);
                command.Parameters.AddWithValue("@WarehouseID", warehouseId);
                command.Parameters.AddWithValue(
   "@UnitID",
   unitId);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        stock = new Stock
                        {
                            StockID = (int)reader["StockID"],
                            VariantID = (int)reader["VariantID"],
                            WarehouseID = (int)reader["WarehouseID"],
                            UnitID =
(int)reader["UnitID"],
                            Quantity = (decimal)reader["Quantity"]
                        };
                    }
                }
            }

            return stock;
        }


        // ===============================
        // GetStockByVariant
        // ===============================
        public static List<Stock> GetStockByVariant(int variantId)
        {
            List<Stock> stocks = new List<Stock>();

            string query = @"SELECT * FROM Stock
                             WHERE VariantID = @VariantID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantID", variantId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        stocks.Add(new Stock
                        {
                            StockID = (int)reader["StockID"],
                            VariantID = (int)reader["VariantID"],
                            WarehouseID = (int)reader["WarehouseID"],
                            UnitID =
(int)reader["UnitID"],
                            Quantity = (decimal)reader["Quantity"]
                        });
                    }
                }
            }

            return stocks;
        }


        // ===============================
        // GetStockByWarehouse
        // ===============================
        public static List<Stock> GetStockByWarehouse(int warehouseId)
        {
            List<Stock> stocks = new List<Stock>();

            string query = @"SELECT * FROM Stock
                             WHERE WarehouseID = @WarehouseID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@WarehouseID", warehouseId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        stocks.Add(new Stock
                        {
                            StockID = (int)reader["StockID"],
                            VariantID = (int)reader["VariantID"],
                            WarehouseID = (int)reader["WarehouseID"],
                            UnitID =
(int)reader["UnitID"],
                            Quantity = (decimal)reader["Quantity"]
                        });
                    }
                }
            }

            return stocks;
        }


        // ===============================
        // Insert (النسخة العادية)
        // ===============================
        public static int Insert(Stock stock)
        {
            string query = @"INSERT INTO Stock
                            (VariantID, WarehouseID,Quantity, UnitID)
                            VALUES
                            (@VariantID, @WarehouseID, @Quantity, @UnitID);
                            SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantID", stock.VariantID);
                command.Parameters.AddWithValue("@WarehouseID", stock.WarehouseID);
                command.Parameters.AddWithValue(
    "@UnitID",
    stock.UnitID);
                command.Parameters.AddWithValue("@Quantity", stock.Quantity);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }


        // ===============================
        // Insert (داخل Transaction)
        // ===============================
        public static int Insert(
            Stock stock,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string query = @"INSERT INTO Stock
                            (VariantID, WarehouseID,Quantity, UnitID)
                            VALUES
                            (@VariantID, @WarehouseID, @Quantity, @UnitID);
                            SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@VariantID", stock.VariantID);
                command.Parameters.AddWithValue("@WarehouseID", stock.WarehouseID);
                command.Parameters.AddWithValue(
    "@UnitID",
    stock.UnitID);
                command.Parameters.AddWithValue("@Quantity", stock.Quantity);

                object result = command.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }


        // ===============================
        // Update (النسخة العادية)
        // ===============================
        public static bool Update(Stock stock)
        {
            string query = @"UPDATE Stock
                             SET Quantity = @Quantity
                             WHERE StockID = @StockID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Quantity", stock.Quantity);
                command.Parameters.AddWithValue("@StockID", stock.StockID);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }


        // ===============================
        // Update (داخل Transaction)
        // ===============================
        public static bool Update(
            Stock stock,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string query = @"UPDATE Stock
                             SET Quantity = @Quantity
                             WHERE StockID = @StockID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@Quantity", stock.Quantity);
                command.Parameters.AddWithValue("@StockID", stock.StockID);

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }

    }
}