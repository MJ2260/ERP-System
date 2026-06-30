using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;

namespace MJERPDataLayer
{
    public class SalesInvoicesDAL
    {
        public static List<SalesInvoice> GetAllSalesInvoices()
            {
                List<SalesInvoice> invoices = new List<SalesInvoice>();

                string query = "SELECT * FROM SalesInvoices";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            invoices.Add(new SalesInvoice
                            {
                                SalesInvoiceID = (int)reader["SalesInvoiceID"],
                                InvoiceNumber = (string)reader["InvoiceNumber"],
                                CustomerID = (int)reader["CustomerID"],
                                WarehouseID = (int)reader["WarehouseID"],
                                InvoiceDate = (DateTime)reader["InvoiceDate"],
                                TotalAmount = (decimal)reader["TotalAmount"],
                                InvoiceDiscountValue = (decimal)reader["InvoiceDiscountValue"],
                                InvoiceDiscountType = (int)reader["InvoiceDiscountType"],
                                InvoiceDiscountAmount = (decimal)reader["InvoiceDiscountAmount"],
                                Notes = reader["Notes"] as string,
                                CreatedByUserID = (int)reader["CreatedByUserID"],
                                BranchID = (int)reader["BranchID"],
                                PaymentTypeID = (int)reader["PaymentTypeID"],
                                StatusID = (int)reader["StatusID"],
                                CreatedDate = (DateTime)reader["CreatedDate"]
                            });
                        }
                    }
                }

                return invoices;
            }


        public static bool UpdateStatus(
    int salesInvoiceID,
    int statusID,
    SqlConnection connection,
    SqlTransaction transaction)
        {
            string query = @"UPDATE SalesInvoices
                     SET StatusID = @StatusID
                     WHERE SalesInvoiceID = @SalesInvoiceID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@SalesInvoiceID", salesInvoiceID);
                command.Parameters.AddWithValue("@StatusID", statusID);

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        public static SalesInvoice GetSalesInvoiceByID(int salesInvoiceID)
            {
                SalesInvoice invoice = null;

                string query = @"SELECT * FROM SalesInvoices
                             WHERE SalesInvoiceID = @SalesInvoiceID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SalesInvoiceID", salesInvoiceID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            invoice = new SalesInvoice
                            {
                                SalesInvoiceID = (int)reader["SalesInvoiceID"],
                                InvoiceNumber = (string)reader["InvoiceNumber"],
                                CustomerID = (int)reader["CustomerID"],
                                WarehouseID = (int)reader["WarehouseID"],
                                InvoiceDate = (DateTime)reader["InvoiceDate"],
                                TotalAmount = (decimal)reader["TotalAmount"],
                                InvoiceDiscountValue = (decimal)reader["InvoiceDiscountValue"],
                                InvoiceDiscountType = (int)reader["InvoiceDiscountType"],
                                InvoiceDiscountAmount = (decimal)reader["InvoiceDiscountAmount"],
                                Notes = reader["Notes"] as string,
                                CreatedByUserID = (int)reader["CreatedByUserID"],
                                BranchID = (int)reader["BranchID"],
                                PaymentTypeID = (int)reader["PaymentTypeID"],
                                StatusID = (int)reader["StatusID"],
                                CreatedDate = (DateTime)reader["CreatedDate"]
                            };
                        }
                    }
                }

                return invoice;
            }


        public static SalesInvoice GetSalesInvoiceByInvoiceNumber(string InvoiceNumber)
        {
            SalesInvoice invoice = null;

            string query = @"SELECT * FROM SalesInvoices
                             WHERE InvoiceNumber = @InvoiceNumber";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@InvoiceNumber", InvoiceNumber);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        invoice = new SalesInvoice
                        {
                            SalesInvoiceID = (int)reader["SalesInvoiceID"],
                            InvoiceNumber = (string)reader["InvoiceNumber"],
                            CustomerID = (int)reader["CustomerID"],
                            WarehouseID = (int)reader["WarehouseID"],
                            InvoiceDate = (DateTime)reader["InvoiceDate"],
                            TotalAmount = (decimal)reader["TotalAmount"],
                            InvoiceDiscountValue = (decimal)reader["InvoiceDiscountValue"],
                            InvoiceDiscountType = (int)reader["InvoiceDiscountType"],
                            InvoiceDiscountAmount = (decimal)reader["InvoiceDiscountAmount"],
                            Notes = reader["Notes"] as string,
                            CreatedByUserID = (int)reader["CreatedByUserID"],
                            BranchID = (int)reader["BranchID"],
                            PaymentTypeID = (int)reader["PaymentTypeID"],
                            StatusID = (int)reader["StatusID"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        };
                    }
                }
            }

            return invoice;
        }


        public static string GetLastInvoiceNumber()
            {
                string lastNumber = null;

                string query = @"SELECT TOP 1 InvoiceNumber
                             FROM SalesInvoices
                             ORDER BY SalesInvoiceID DESC";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null)
                        lastNumber = result.ToString();
                }

                return lastNumber;
            }


            public static int Insert(
                SalesInvoice invoice,
                SqlConnection connection,
                SqlTransaction transaction)
            {
                string query = @"INSERT INTO SalesInvoices
                    (InvoiceNumber, CustomerID, WarehouseID, InvoiceDate, TotalAmount,
                     InvoiceDiscountValue, InvoiceDiscountType, InvoiceDiscountAmount,
                     Notes, CreatedByUserID, BranchID, PaymentTypeID, StatusID)
                    VALUES
                    (@InvoiceNumber, @CustomerID, @WarehouseID, @InvoiceDate, @TotalAmount,
                     @InvoiceDiscountValue, @InvoiceDiscountType, @InvoiceDiscountAmount,
                     @Notes, @CreatedByUserID, @BranchID, @PaymentTypeID, @StatusID);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@InvoiceNumber", invoice.InvoiceNumber);
                    command.Parameters.AddWithValue("@CustomerID", invoice.CustomerID);
                    command.Parameters.AddWithValue("@WarehouseID", invoice.WarehouseID);
                    command.Parameters.AddWithValue("@InvoiceDate", invoice.InvoiceDate);
                    command.Parameters.AddWithValue("@TotalAmount", invoice.TotalAmount);
                    command.Parameters.AddWithValue("@InvoiceDiscountValue", invoice.InvoiceDiscountValue);
                    command.Parameters.AddWithValue("@InvoiceDiscountType", invoice.InvoiceDiscountType);
                    command.Parameters.AddWithValue("@InvoiceDiscountAmount", invoice.InvoiceDiscountAmount);
                    command.Parameters.AddWithValue("@Notes", (object)invoice.Notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CreatedByUserID", invoice.CreatedByUserID);
                    command.Parameters.AddWithValue("@BranchID", invoice.BranchID);
                    command.Parameters.AddWithValue("@PaymentTypeID", invoice.PaymentTypeID);
                    command.Parameters.AddWithValue("@StatusID", invoice.StatusID);

                    object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }
    
}

