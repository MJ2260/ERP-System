using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Entities;
using Shared.DTOs;

namespace MJERPDataLayer
{
    public class PurchaseReturnItemsDAL
    {
            public static List<PurchaseReturnItem> GetItemsByPurchaseReturnID(int purchaseReturnID)
            {
                List<PurchaseReturnItem> items = new List<PurchaseReturnItem>();


        string query = @"SELECT * FROM PurchaseReturnItems
                         WHERE PurchaseReturnID = @PurchaseReturnID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PurchaseReturnID", purchaseReturnID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new PurchaseReturnItem
                            {
                                PurchaseReturnItemID = (int)reader["PurchaseReturnItemID"],
                                PurchaseReturnID = (int)reader["PurchaseReturnID"],
                                VariantID = (int)reader["VariantID"],
                                UnitID = (int)reader["UnitID"],
                                Quantity = (decimal)reader["Quantity"],
                                UnitPrice = (decimal)reader["UnitPrice"],
                                TotalPrice = (decimal)reader["TotalPrice"]
                            });
                        }
                    }
                }

                return items;
            }


            public static int Insert(PurchaseReturnItem item)
            {
            string query = @"INSERT INTO PurchaseReturnItems
        (PurchaseReturnID, PurchaseInvoiceItemID, VariantID, UnitID,
         Quantity, UnitPrice, TotalPrice)
        VALUES
        (@PurchaseReturnID, @PurchaseInvoiceItemID, @VariantID, @UnitID,
         @Quantity, @UnitPrice, @TotalPrice);
        SELECT SCOPE_IDENTITY();";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PurchaseReturnID", item.PurchaseReturnID);
                    command.Parameters.AddWithValue("@VariantID", item.VariantID);
                    command.Parameters.AddWithValue("@UnitID", item.UnitID);
                command.Parameters.AddWithValue("@PurchaseInvoiceItemID", item.PurchaseInvoiceItemID);
                command.Parameters.AddWithValue("@Quantity", item.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                    command.Parameters.AddWithValue("@TotalPrice", item.TotalPrice);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int newID))
                        return newID;

                    return -1;
                }
            }

        public static decimal GetTotalReturnedQuantity(int purchaseInvoiceItemID)
        {
            decimal total = 0;

            string query = @"SELECT ISNULL(SUM(Quantity), 0)
                 FROM PurchaseReturnItems
                 WHERE PurchaseInvoiceItemID = @PurchaseInvoiceItemID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PurchaseInvoiceItemID", purchaseInvoiceItemID);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    total = Convert.ToDecimal(result);
            }

            return total;

        }

        public static List<PurchaseReturnItemDTO> GetInvoiceItemsForReturn(int purchaseInvoiceId, int warehouseId)
        {
            List<PurchaseReturnItemDTO> list = new List<PurchaseReturnItemDTO>();

            using (SqlConnection conn = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetPurchaseInvoiceItemsForReturn", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PurchaseInvoiceID", purchaseInvoiceId);
                    cmd.Parameters.AddWithValue("@WarehouseID", warehouseId);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PurchaseReturnItemDTO
                            {
                                PurchaseInvoiceItemID = Convert.ToInt32(reader["PurchaseInvoiceItemID"]),
                                VariantID = Convert.ToInt32(reader["VariantID"]),
                                UnitID = Convert.ToInt32(reader["UnitID"]),
                                ProductName = reader["ProductName"].ToString(),

                                PurchasedQuantity = Convert.ToDecimal(reader["PurchasedQuantity"]),
                                ReturnedQuantity = Convert.ToDecimal(reader["ReturnedQuantity"]),
                                RemainingQuantity = Convert.ToDecimal(reader["RemainingQuantity"]),
                                StockQuantity = Convert.ToDecimal(reader["StockQuantity"]),
                                UnitPrice = Convert.ToDecimal(reader["UnitPrice"])
                            });
                        }
                    }
                }
            }

            return list;
        }
        public static int Insert(
                PurchaseReturnItem item,
                SqlConnection connection,
                SqlTransaction transaction)
            {
            string query = @"INSERT INTO PurchaseReturnItems
        (PurchaseReturnID, PurchaseInvoiceItemID, VariantID, UnitID,
         Quantity, UnitPrice, TotalPrice)
        VALUES
        (@PurchaseReturnID, @PurchaseInvoiceItemID, @VariantID, @UnitID,
         @Quantity, @UnitPrice, @TotalPrice);
        SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                command.Parameters.AddWithValue("@PurchaseInvoiceItemID", item.PurchaseInvoiceItemID);
                command.Parameters.AddWithValue("@PurchaseReturnID", item.PurchaseReturnID);
                    command.Parameters.AddWithValue("@VariantID", item.VariantID);
                    command.Parameters.AddWithValue("@UnitID", item.UnitID);
                    command.Parameters.AddWithValue("@Quantity", item.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                    command.Parameters.AddWithValue("@TotalPrice", item.TotalPrice);

                    object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
    }
}



