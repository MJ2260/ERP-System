using System;
using Entities;
using System.Collections.Generic;
using System.Data.SqlClient;


namespace MJERPDataLayer
{
    public class StockAdjustmentItemsDAL
    {
        public static int Insert(
            StockAdjustmentItem item,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string query = @"INSERT INTO StockAdjustmentItems
(
    AdjustmentID,
    VariantID,
    QuantityDifference,
    Notes,
    UnitID
)
VALUES
(
    @AdjustmentID,
    @VariantID,
    @QuantityDifference,
    @Notes,
    @UnitID
);

SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@AdjustmentID", item.AdjustmentID);
                command.Parameters.AddWithValue("@VariantID", item.VariantID);
                command.Parameters.AddWithValue("@QuantityDifference", item.QuantityDifference);
                command.Parameters.AddWithValue("@Notes", (object)item.Notes ?? DBNull.Value);
                command.Parameters.AddWithValue(
    "@UnitID",
    item.UnitID);
                object result = command.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }

        public static List<StockAdjustmentItem> GetItemsByAdjustmentID(int adjustmentID)
        {
            List<StockAdjustmentItem> items = new List<StockAdjustmentItem>();

            string query = @"SELECT * FROM StockAdjustmentItems
                     WHERE AdjustmentID = @AdjustmentID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@AdjustmentID", adjustmentID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new StockAdjustmentItem
                        {
                            AdjustmentItemID = (int)reader["AdjustmentItemID"],
                            AdjustmentID = (int)reader["AdjustmentID"],
                            VariantID = (int)reader["VariantID"],
                            UnitID =
    (int)reader["UnitID"],
                            QuantityDifference = (decimal)reader["QuantityDifference"],
                            Notes = reader["Notes"] as string
                        });
                    }
                }
            }

            return items;
        }
    }
}