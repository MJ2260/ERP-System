using System;
using Entities;
using System.Data.SqlClient;
using Shared.DTOs;
using System.Data;


namespace MJERPDataLayer
{
    public class StockAdjustmentsDAL
    {


        public static int Insert(
            StockAdjustment adjustment,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string query = @"INSERT INTO StockAdjustments
                    (WarehouseID, AdjustmentDate, CreatedByUserID, AdjustmentTypeID, MovementTypeID)
                    VALUES
                    (@WarehouseID, @AdjustmentDate, @CreatedByUserID, @AdjustmentTypeID, @MovementTypeID);
                    SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@WarehouseID", adjustment.WarehouseID);
                command.Parameters.AddWithValue("@AdjustmentDate", adjustment.AdjustmentDate);
                command.Parameters.AddWithValue("@CreatedByUserID", adjustment.CreatedByUserID);
                command.Parameters.AddWithValue("@AdjustmentTypeID", adjustment.AdjustmentTypeID);
                command.Parameters.AddWithValue("@MovementTypeID", adjustment.MovementTypeID);

                object result = command.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
        public static AdjustmentItemDto
GetAdjustmentItemByBarcode(
    string barcode,
    int warehouseID)
        {
            AdjustmentItemDto item = null;

            using (SqlConnection connection =
                   new SqlConnection(
                       clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                       new SqlCommand(
                           "GetAdjustmentItemByBarcode",
                           connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@Barcode",
                        barcode);

                    command.Parameters.AddWithValue(
                        "@WarehouseID",
                        warehouseID);

                    connection.Open();

                    using (SqlDataReader reader =
                           command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item =
                                new AdjustmentItemDto
                                {
                                    VariantID =
                                        (int)reader["VariantID"],

                                    Barcode =
                                        reader["Barcode"]
                                        .ToString(),

                                    ProductName =
                                        reader["ProductName"]
                                        .ToString(),
                                    UnitName = reader["UnitName"]
                                        .ToString(),

                                    VariantName =
                                        reader["VariantName"]
                                        .ToString(),

                                    UnitID =
                                        (int)reader["UnitID"],

                                    CurrentStock =
                                        Convert.ToDecimal(
                                            reader[
                                                "CurrentStock"
                                            ])
                                };
                        }
                    }
                }
            }

            return item;
        }
        public static StockAdjustment GetByID(int adjustmentID)
        {
            StockAdjustment adjustment = null;

            string query = @"SELECT * FROM StockAdjustments
                             WHERE AdjustmentID = @AdjustmentID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@AdjustmentID", adjustmentID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        adjustment = new StockAdjustment
                        {
                            AdjustmentID = (int)reader["AdjustmentID"],
                            WarehouseID = (int)reader["WarehouseID"],
                            AdjustmentDate = (DateTime)reader["AdjustmentDate"],
                            CreatedByUserID = (int)reader["CreatedByUserID"],
                            AdjustmentTypeID = (int)reader["AdjustmentTypeID"],
                            MovementTypeID = (int)reader["MovementTypeID"]
                        };
                    }
                }
            }

            return adjustment;
        }

    }

}

