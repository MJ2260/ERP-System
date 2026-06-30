using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using Shared.DTOs;

namespace MJERPDataLayer
{
    public class SalesReturnsDAL
    {
        public static SalesReturn GetSalesReturnByID(int salesReturnID)
            {
                SalesReturn salesReturn = null;

                string query = @"SELECT * FROM SalesReturns
                             WHERE SalesReturnID = @SalesReturnID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SalesReturnID", salesReturnID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            salesReturn = new SalesReturn
                            {
                                SalesReturnID = (int)reader["SalesReturnID"],
                                SalesInvoiceID = (int)reader["SalesInvoiceID"],
                                ReturnDate = (DateTime)reader["ReturnDate"],
                                TotalReturnAmount = (decimal)reader["TotalReturnAmount"],
                                Notes = reader["Notes"] as string,
                                CreatedByUserID = (int)reader["CreatedByUserID"]
                            };
                        }
                    }
                }

                return salesReturn;
            }

        public static List<SalesReturnItemDTO> GetInvoiceItemsForReturn(int invoiceId)
        {
            List<SalesReturnItemDTO> list = new List<SalesReturnItemDTO>();

            using (SqlConnection conn = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetInvoiceItemsForReturn", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@InvoiceID", invoiceId);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SalesReturnItemDTO item = new SalesReturnItemDTO();

                            item.SalesInvoiceItemID = Convert.ToInt32(reader["SalesInvoiceItemID"]);
                            item.VariantID = Convert.ToInt32(reader["VariantID"]);
                            item.UnitID = Convert.ToInt32(reader["UnitID"]);
                            item.ProductName = reader["ProductName"].ToString();

                            item.SoldQuantity = Convert.ToDecimal(reader["SoldQuantity"]);
                            item.ReturnedQuantity = Convert.ToDecimal(reader["ReturnedQuantity"]);
                            item.RemainingQuantity = Convert.ToDecimal(reader["RemainingQuantity"]);
                            item.UnitPrice = Convert.ToDecimal(reader["UnitPrice"]);

                            list.Add(item);
                        }
                    }
                }
            }

            return list;
        }
        public static List<SalesReturn> GetReturnsByInvoiceID(int salesInvoiceID)
            {
                List<SalesReturn> returns = new List<SalesReturn>();

                string query = @"SELECT * FROM SalesReturns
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
                            returns.Add(new SalesReturn
                            {
                                SalesReturnID = (int)reader["SalesReturnID"],
                                SalesInvoiceID = (int)reader["SalesInvoiceID"],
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
                SalesReturn salesReturn,
                SqlConnection connection,
                SqlTransaction transaction)
            {
                string query = @"INSERT INTO SalesReturns
                            (SalesInvoiceID, ReturnDate, TotalReturnAmount, Notes, CreatedByUserID)
                            VALUES
                            (@SalesInvoiceID, @ReturnDate, @TotalReturnAmount, @Notes, @CreatedByUserID);
                            SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@SalesInvoiceID", salesReturn.SalesInvoiceID);
                    command.Parameters.AddWithValue("@ReturnDate", salesReturn.ReturnDate);
                    command.Parameters.AddWithValue("@TotalReturnAmount", salesReturn.TotalReturnAmount);
                    command.Parameters.AddWithValue("@Notes", (object)salesReturn.Notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CreatedByUserID", salesReturn.CreatedByUserID);

                    object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        
    }
}

