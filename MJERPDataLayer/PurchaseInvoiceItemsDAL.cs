using System;
using System.Collections.Generic;
using System.Data.SqlClient;

using Entities;

namespace MJERPDataLayer
{
    public class PurchaseInvoiceItemsDAL
    {
            public static List<PurchaseInvoiceItem> GetItemsByPurchaseInvoiceID(int purchaseInvoiceID)
            {
                List<PurchaseInvoiceItem> items = new List<PurchaseInvoiceItem>();

                string query = @"SELECT * FROM PurchaseInvoiceItems
                             WHERE PurchaseInvoiceID = @PurchaseInvoiceID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PurchaseInvoiceID", purchaseInvoiceID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new PurchaseInvoiceItem
                            {
                                PurchaseInvoiceItemID = (int)reader["PurchaseInvoiceItemID"],
                                PurchaseInvoiceID = (int)reader["PurchaseInvoiceID"],
                                VariantID = (int)reader["VariantID"],
                                UnitID = (int)reader["UnitID"],
                                Quantity = (decimal)reader["Quantity"],
                                UnitPrice = (decimal)reader["UnitPrice"],
                                SalePrice = (decimal)reader["SalePrice"],   // 🔥 جديد
                                TotalPrice = (decimal)reader["TotalPrice"]
                            });
                        }
                    }
                }

                return items;
            }



            public static int Insert(PurchaseInvoiceItem item)
            {
                string query = @"INSERT INTO PurchaseInvoiceItems
(PurchaseInvoiceID, VariantID, UnitID, Quantity, UnitPrice, SalePrice)
VALUES
(@PurchaseInvoiceID, @VariantID, @UnitID, @Quantity, @UnitPrice, @SalePrice);
SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PurchaseInvoiceID", item.PurchaseInvoiceID);
                    command.Parameters.AddWithValue("@VariantID", item.VariantID);
                    command.Parameters.AddWithValue("@UnitID", item.UnitID);
                    command.Parameters.AddWithValue("@Quantity", item.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                command.Parameters.AddWithValue("@SalePrice", item.SalePrice);

                connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int newID))
                        return newID;

                    return -1;
                }
            }
        public static PurchaseInvoiceItem GetItemByPurchaseInvoiceItemID(int PurchaseInvoiceItemID)
        {
            PurchaseInvoiceItem item = new PurchaseInvoiceItem();


string query = @"SELECT * FROM PurchaseInvoiceItems
                 WHERE PurchaseInvoiceItemID = @PurchaseInvoiceItemID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PurchaseInvoiceItemID", PurchaseInvoiceItemID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        item.PurchaseInvoiceItemID = (int)reader["PurchaseInvoiceItemID"];
                        item.PurchaseInvoiceID = (int)reader["PurchaseInvoiceID"];
                        item.VariantID = (int)reader["VariantID"];
                        item.UnitID = (int)reader["UnitID"];
                        item.Quantity = (decimal)reader["Quantity"];
                        item.UnitPrice = (decimal)reader["UnitPrice"];
                        item.SalePrice = (decimal)reader["SalePrice"]; // 🔥 جديد
                        item.TotalPrice = (decimal)reader["TotalPrice"];
                    }
                }
            }

            return item;


}



        public static int Insert(
                PurchaseInvoiceItem item,
                SqlConnection connection,
                SqlTransaction transaction)
            {
            string query = @"INSERT INTO PurchaseInvoiceItems
(PurchaseInvoiceID, VariantID, UnitID, Quantity, UnitPrice,  SalePrice)
VALUES
(@PurchaseInvoiceID, @VariantID, @UnitID, @Quantity, @UnitPrice, @SalePrice);
SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@PurchaseInvoiceID", item.PurchaseInvoiceID);
                    command.Parameters.AddWithValue("@VariantID", item.VariantID);
                    command.Parameters.AddWithValue("@UnitID", item.UnitID);
                    command.Parameters.AddWithValue("@Quantity", item.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                command.Parameters.AddWithValue("@SalePrice", item.SalePrice);
                object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
    } 
    

}
