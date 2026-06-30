using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class SalesInvoiceItemsDAL
    {
            public static List<SalesInvoiceItem> GetItemsBySalesInvoiceID(int salesInvoiceID)
            {
                List<SalesInvoiceItem> items = new List<SalesInvoiceItem>();

                string query = @"SELECT * FROM SalesInvoiceItems
                             WHERE SalesInvoiceID = @SalesInvoiceID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SalesInvoiceID", salesInvoiceID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new SalesInvoiceItem
                            {
                                SalesInvoiceItemID = (int)reader["SalesInvoiceItemID"],
                                SalesInvoiceID = (int)reader["SalesInvoiceID"],
                                VariantID = (int)reader["VariantID"],
                                UnitID = (int)reader["UnitID"],
                                Quantity = (decimal)reader["Quantity"],
                                UnitPrice = (decimal)reader["UnitPrice"],
                                CostPrice =(decimal)reader["CostPrice"],
                                ReturnedQuantity =
(decimal)reader["ReturnedQuantity"],
                                DiscountValue = (decimal)reader["DiscountValue"],
                                DiscountType = (int)reader["DiscountType"],
                                DiscountAmount = (decimal)reader["DiscountAmount"],
                                TotalPrice = (decimal)reader["TotalPrice"]
                            });
                        }
                    }
                }

                return items;
            }


        public static SalesInvoiceItem GetItemBySalesInvoiceItemID(int SalesInvoiceItemID)
        {
            SalesInvoiceItem item = new SalesInvoiceItem();

            string query = @"SELECT * FROM SalesInvoiceItems
                             WHERE SalesInvoiceItemID = @SalesInvoiceItemID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@SalesInvoiceItemID", SalesInvoiceItemID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {

                        item.SalesInvoiceItemID = (int)reader["SalesInvoiceItemID"];
                        item.SalesInvoiceID = (int)reader["SalesInvoiceID"];
                        item.VariantID = (int)reader["VariantID"];
                        item.UnitID = (int)reader["UnitID"]; 
                        item.ReturnedQuantity =(decimal)reader["ReturnedQuantity"];
                        item.Quantity = (decimal)reader["Quantity"];
                        item.UnitPrice = (decimal)reader["UnitPrice"];
                        item.DiscountValue = (decimal)reader["DiscountValue"]; 
                        item.CostPrice =(decimal)reader["CostPrice"];
                        item.DiscountType = (int)reader["DiscountType"];
                        item.DiscountAmount = (decimal)reader["DiscountAmount"];
                        item.TotalPrice = (decimal)reader["TotalPrice"];
                        
                    }
                }
            }

            return item;
        }


        public static int Insert(SalesInvoiceItem item)
            {
                string query = @"INSERT INTO SalesInvoiceItems
                            (SalesInvoiceID, VariantID, UnitID, Quantity, UnitPrice,
                             DiscountValue, DiscountType, DiscountAmount, TotalPrice,CostPrice)
                            VALUES
                            (@SalesInvoiceID, @VariantID, @UnitID, @Quantity, @UnitPrice,
                             @DiscountValue, @DiscountType, @DiscountAmount, @TotalPrice,@CostPrice);
                            SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SalesInvoiceID", item.SalesInvoiceID);
                    command.Parameters.AddWithValue("@VariantID", item.VariantID);
                    command.Parameters.AddWithValue("@UnitID", item.UnitID);
                    command.Parameters.AddWithValue("@Quantity", item.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                    command.Parameters.AddWithValue("@DiscountValue", item.DiscountValue);
                command.Parameters.AddWithValue("@CostPrice", item.CostPrice);
                command.Parameters.AddWithValue("@DiscountType", item.DiscountType);
                    command.Parameters.AddWithValue("@DiscountAmount", item.DiscountAmount);
                    command.Parameters.AddWithValue("@TotalPrice", item.TotalPrice);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int newID))
                        return newID;

                    return -1;
                }
            }


            public static int Insert(
                SalesInvoiceItem item,
                SqlConnection connection,
                SqlTransaction transaction)
            {
                string query = @"INSERT INTO SalesInvoiceItems
                            (SalesInvoiceID, VariantID, UnitID, Quantity, UnitPrice,
                             DiscountValue, DiscountType, DiscountAmount, TotalPrice,CostPrice)
                            VALUES
                            (@SalesInvoiceID, @VariantID, @UnitID, @Quantity, @UnitPrice,
                             @DiscountValue, @DiscountType, @DiscountAmount, @TotalPrice,@CostPrice);
                            SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@SalesInvoiceID", item.SalesInvoiceID);
                    command.Parameters.AddWithValue("@VariantID", item.VariantID);
                    command.Parameters.AddWithValue("@UnitID", item.UnitID);
                    command.Parameters.AddWithValue("@Quantity", item.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                command.Parameters.AddWithValue( "@CostPrice",item.CostPrice);
                command.Parameters.AddWithValue("@DiscountValue", item.DiscountValue);
                    command.Parameters.AddWithValue("@DiscountType", item.DiscountType);
                    command.Parameters.AddWithValue("@DiscountAmount", item.DiscountAmount);
                    command.Parameters.AddWithValue("@TotalPrice", item.TotalPrice);

                    object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }


        public static bool ApplyReturnToInvoiceItem(
    int salesInvoiceItemID,
    decimal returnedQty,
    SqlConnection connection,
    SqlTransaction transaction)
        {
            string query = @"
    UPDATE SalesInvoiceItems
    SET ReturnedQuantity =
        ReturnedQuantity + @ReturnedQty
    WHERE SalesInvoiceItemID =
        @SalesInvoiceItemID";

            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue(
                    "@SalesInvoiceItemID",
                    salesInvoiceItemID);

                command.Parameters.AddWithValue(
                    "@ReturnedQty",
                    returnedQty);

                return command.ExecuteNonQuery() > 0;
            }
        }
    }
    
}

