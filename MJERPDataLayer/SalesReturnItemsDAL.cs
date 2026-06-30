using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;

namespace MJERPDataLayer
{
    public class SalesReturnItemsDAL
    { 
        public static List<SalesReturnItem> GetItemsBySalesReturnID(int salesReturnID)
            {
                List<SalesReturnItem> items = new List<SalesReturnItem>();

                string query = @"SELECT * FROM SalesReturnItems
                             WHERE SalesReturnID = @SalesReturnID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SalesReturnID", salesReturnID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new SalesReturnItem
                            {
                                SalesReturnItemID = (int)reader["SalesReturnItemID"],
                                SalesReturnID = (int)reader["SalesReturnID"],
                                SalesInvoiceItemID = (int)reader["SalesInvoiceItemID"],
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


            public static int Insert(SalesReturnItem item)
            {
                string query = @"INSERT INTO SalesReturnItems
                            (SalesReturnID, SalesInvoiceItemID, VariantID, UnitID,
                             Quantity, UnitPrice, TotalPrice)
                            VALUES
                            (@SalesReturnID, @SalesInvoiceItemID, @VariantID, @UnitID,
                             @Quantity, @UnitPrice, @TotalPrice);
                            SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SalesReturnID", item.SalesReturnID);
                    command.Parameters.AddWithValue("@SalesInvoiceItemID", item.SalesInvoiceItemID);
                    command.Parameters.AddWithValue("@VariantID", item.VariantID);
                    command.Parameters.AddWithValue("@UnitID", item.UnitID);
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

        public static decimal GetTotalReturnedQuantity(int salesInvoiceItemID)
        {
            decimal total = 0;

            string query = @"SELECT ISNULL(SUM(Quantity), 0)
                     FROM SalesReturnItems
                     WHERE SalesInvoiceItemID = @SalesInvoiceItemID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@SalesInvoiceItemID", salesInvoiceItemID);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                    total = Convert.ToDecimal(result);
            }

            return total;
        }

        public static int Insert(
                SalesReturnItem item,
                SqlConnection connection,
                SqlTransaction transaction)
            {
                string query = @"INSERT INTO SalesReturnItems
                            (SalesReturnID, SalesInvoiceItemID, VariantID, UnitID,
                             Quantity, UnitPrice,ConditionStatus)
                            VALUES
                            (@SalesReturnID, @SalesInvoiceItemID, @VariantID, @UnitID,
                             @Quantity, @UnitPrice,@ConditionStatus);
                            SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@SalesReturnID", item.SalesReturnID);
                    command.Parameters.AddWithValue("@SalesInvoiceItemID", item.SalesInvoiceItemID);
                    command.Parameters.AddWithValue("@VariantID", item.VariantID);
                    command.Parameters.AddWithValue("@UnitID", item.UnitID);
                    command.Parameters.AddWithValue("@Quantity", item.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                command.Parameters.AddWithValue("@ConditionStatus", item.ConditionStatus);


                object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        
    }
}

