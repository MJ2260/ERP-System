using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;

namespace MJERPDataLayer
{
    public class StockTransfersItemsDAL
    {
        public static List<StockTransferItem> GetItemsByTransferID(int transferID)
        {
            List<StockTransferItem> items = new List<StockTransferItem>();

            string query = @"SELECT * FROM StockTransferItems
                     WHERE TransferID = @TransferID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TransferID", transferID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new StockTransferItem
                        {
                            TransferItemID = (int)reader["TransferItemID"],
                            TransferID = (int)reader["TransferID"],
                            VariantID = (int)reader["VariantID"],
                            Quantity = (decimal)reader["Quantity"]
                        });
                    }
                }
            }

            return items;
        }
        public static int Insert(StockTransferItem transferItem)
        {
            string query = @"INSERT INTO StockTransferItems
                            (TransferID, VariantID, Quantity)
                            VALUES
                            (@TransferID, @VariantID, @Quantity);
                            SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TransferID", transferItem.TransferID);
                command.Parameters.AddWithValue("@VariantID", transferItem.VariantID);
                command.Parameters.AddWithValue("@Quantity", transferItem.Quantity);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }


        public static int Insert(
      StockTransferItem item,
      SqlConnection connection,
      SqlTransaction transaction)
        {
            string query = @"INSERT INTO StockTransferItems
                    (TransferID, VariantID, Quantity)
                    VALUES
                    (@TransferID, @VariantID, @Quantity);
                    SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@TransferID", item.TransferID);
                command.Parameters.AddWithValue("@VariantID", item.VariantID);
                command.Parameters.AddWithValue("@Quantity", item.Quantity);

                object result = command.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
    }
}