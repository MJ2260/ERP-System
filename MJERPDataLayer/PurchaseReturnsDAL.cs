using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class PurchaseReturnsDAL
    {
        public static PurchaseReturn GetPurchaseReturnByID(int purchaseReturnID)
        {
            PurchaseReturn purchaseReturn = null;

            string query = @"SELECT * FROM PurchaseReturns
                         WHERE PurchaseReturnID = @PurchaseReturnID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PurchaseReturnID", purchaseReturnID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        purchaseReturn = new PurchaseReturn
                        {
                            PurchaseReturnID = (int)reader["PurchaseReturnID"],
                            PurchaseInvoiceID = (int)reader["PurchaseInvoiceID"],
                            ReturnDate = (DateTime)reader["ReturnDate"],
                            TotalReturnAmount = (decimal)reader["TotalReturnAmount"],
                            Notes = reader["Notes"] as string,
                            CreatedByUserID = (int)reader["CreatedByUserID"]
                        };
                    }
                }
            }

            return purchaseReturn;
        }


        public static List<PurchaseReturn> GetReturnsByInvoiceID(int purchaseInvoiceID)
        {
            List<PurchaseReturn> returns = new List<PurchaseReturn>();

            string query = @"SELECT * FROM PurchaseReturns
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
                        returns.Add(new PurchaseReturn
                        {
                            PurchaseReturnID = (int)reader["PurchaseReturnID"],
                            PurchaseInvoiceID = (int)reader["PurchaseInvoiceID"],
                            ReturnDate = (DateTime)reader["ReturnDate"],
                            TotalReturnAmount = (decimal)reader["TotalReturnAmount"],
                            Notes = reader["Notes"] as string,
                            CreatedByUserID = (int)reader["CreatedByUserID"]
                        });
                    }
                }
            }

            return returns;
        }


        public static int Insert(
            PurchaseReturn purchaseReturn,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string query = @"INSERT INTO PurchaseReturns
                        (PurchaseInvoiceID, ReturnDate, TotalReturnAmount, Notes, CreatedByUserID)
                        VALUES
                        (@PurchaseInvoiceID, @ReturnDate, @TotalReturnAmount, @Notes, @CreatedByUserID);
                        SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@PurchaseInvoiceID", purchaseReturn.PurchaseInvoiceID);
                command.Parameters.AddWithValue("@ReturnDate", purchaseReturn.ReturnDate);
                command.Parameters.AddWithValue("@TotalReturnAmount", purchaseReturn.TotalReturnAmount);
                command.Parameters.AddWithValue("@Notes", (object)purchaseReturn.Notes ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedByUserID", purchaseReturn.CreatedByUserID);

                object result = command.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
    }
}