using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;

namespace MJERPDataLayer
{
    public class PurchaseInvoicesDAL
    {
        //public static List<PurchaseInvoice> GetAllPurchaseInvoices()
        //{
        //    List<PurchaseInvoice> invoices = new List<PurchaseInvoice>();

        //    string query = "SELECT * FROM PurchaseInvoices";

        //    using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
        //    using (SqlCommand command = new SqlCommand(query, connection))
        //    {
        //        connection.Open();

        //        using (SqlDataReader reader = command.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                invoices.Add(new PurchaseInvoice
        //                {
        //                    PurchaseInvoiceID = (int)reader["PurchaseInvoiceID"],
        //                    InvoiceNumber = (string)reader["InvoiceNumber"],
        //                    SupplierID = (int)reader["SupplierID"],
        //                    WarehouseID = (int)reader["WarehouseID"],
        //                    InvoiceDate = (DateTime)reader["InvoiceDate"],
        //                    TotalAmount = (decimal)reader["TotalAmount"],
        //                    PaidAmount = (decimal)reader["PaidAmount"],
        //                    RemainingAmount = (decimal)reader["RemainingAmount"],
        //                    Notes = reader["Notes"] as string,
        //                    CreatedByUserID = (int)reader["CreatedByUserID"],
        //                    BranchID = (int)reader["BranchID"],

        //                    PaymentTypeID = (int)reader["PaymentTypeID"]
        //                });
        //            }
        //        }
        //    }

        //    return invoices;
        //}

        public static PurchaseInvoice GetPurchaseInvoiceByInvoiceNumber(string invoiceNumber)
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber))
                return null;

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                string query = @"
            SELECT TOP 1 *
            FROM PurchaseInvoices
            WHERE InvoiceNumber = @InvoiceNumber";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);

                    connection.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new PurchaseInvoice
                            {
                                PurchaseInvoiceID = Convert.ToInt32(reader["PurchaseInvoiceID"]),
                                InvoiceNumber = reader["InvoiceNumber"].ToString(),
                                SupplierID = Convert.ToInt32(reader["SupplierID"]),
                                InvoiceDate = Convert.ToDateTime(reader["InvoiceDate"]),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                PaidAmount = reader["PaidAmount"] != DBNull.Value ? Convert.ToDecimal(reader["PaidAmount"]) : 0,
                                RemainingAmount = reader["RemainingAmount"] != DBNull.Value ? Convert.ToDecimal(reader["RemainingAmount"]) : 0,
                                PaymentTypeID = Convert.ToInt32(reader["PaymentTypeID"]),
                                WarehouseID = Convert.ToInt32(reader["WarehouseID"]),
                                CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"])
                            };
                        }
                    }
                }
            }

            return null;
        }
        public static decimal GetTotalDebt()
        {
            decimal totalDebt = 0;

            string query = @"
    SELECT ISNULL(SUM(RemainingAmount), 0)
    FROM PurchaseInvoices
    WHERE RemainingAmount > 0";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                    totalDebt = Convert.ToDecimal(result);
            }

            return totalDebt;
        }
        public static List<PurchaseInvoice> GetAllPurchaseInvoices()
        {
            List<PurchaseInvoice> invoices = new List<PurchaseInvoice>();

            string query = @"
    SELECT 
        pi.PurchaseInvoiceID,
        pi.InvoiceNumber,
        pi.SupplierID,
        s.SupplierName,
        pi.WarehouseID,
        pi.InvoiceDate,
        pi.TotalAmount,
        pi.PaidAmount,
        pi.RemainingAmount,
        pi.Notes,
        pi.CreatedByUserID,
        pi.BranchID,
        pi.PaymentTypeID
    FROM PurchaseInvoices pi
    JOIN Suppliers s ON pi.SupplierID = s.SupplierID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        invoices.Add(new PurchaseInvoice
                        {
                            PurchaseInvoiceID = (int)reader["PurchaseInvoiceID"],
                            InvoiceNumber = (string)reader["InvoiceNumber"],
                            SupplierID = (int)reader["SupplierID"],

                            // 🔥 هنا المهم
                            SupplierInfo = new Supplier
                            {
                                SupplierName = reader["SupplierName"].ToString()
                            },

                            WarehouseID = (int)reader["WarehouseID"],
                            InvoiceDate = (DateTime)reader["InvoiceDate"],
                            TotalAmount = (decimal)reader["TotalAmount"],
                            PaidAmount = (decimal)reader["PaidAmount"],
                            RemainingAmount = (decimal)reader["RemainingAmount"],
                            Notes = reader["Notes"] as string,
                            CreatedByUserID = (int)reader["CreatedByUserID"],
                            BranchID = (int)reader["BranchID"],
                            PaymentTypeID = (int)reader["PaymentTypeID"]
                        });
                    }
                }
            }

            return invoices;
        }

        public static PurchaseInvoice GetPurchaseInvoiceByID(int purchaseInvoiceID)
        {
            PurchaseInvoice invoice = null;

            string query = @"SELECT * FROM PurchaseInvoices
                             WHERE PurchaseInvoiceID = @PurchaseInvoiceID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PurchaseInvoiceID", purchaseInvoiceID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        invoice = new PurchaseInvoice
                        {
                            PurchaseInvoiceID = (int)reader["PurchaseInvoiceID"],
                            InvoiceNumber = (string)reader["InvoiceNumber"],
                            SupplierID = (int)reader["SupplierID"],
                            WarehouseID = (int)reader["WarehouseID"],
                            InvoiceDate = (DateTime)reader["InvoiceDate"],
                            TotalAmount = (decimal)reader["TotalAmount"],
                            PaidAmount = (decimal)reader["PaidAmount"],
                            RemainingAmount = (decimal)reader["RemainingAmount"],
                            Notes = reader["Notes"] as string,
                            CreatedByUserID = (int)reader["CreatedByUserID"],
                            BranchID = (int)reader["BranchID"],

                            PaymentTypeID = (int)reader["PaymentTypeID"]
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
                             FROM PurchaseInvoices
                             ORDER BY PurchaseInvoiceID DESC";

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

        public static bool UpdatePayment(
    PurchaseInvoice invoice,
    SqlConnection connection,
    SqlTransaction transaction)
        {
            string query = @"UPDATE PurchaseInvoices
                     SET PaidAmount = @PaidAmount,
                         RemainingAmount = @RemainingAmount
                     WHERE PurchaseInvoiceID = @PurchaseInvoiceID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@PaidAmount", invoice.PaidAmount);
                command.Parameters.AddWithValue("@RemainingAmount", invoice.RemainingAmount);
                command.Parameters.AddWithValue("@PurchaseInvoiceID", invoice.PurchaseInvoiceID);

                return command.ExecuteNonQuery() > 0;
            }
        }

        public static int Insert(
            PurchaseInvoice invoice,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            string query = @"INSERT INTO PurchaseInvoices
(InvoiceNumber, SupplierID, InvoiceDate, TotalAmount, PaidAmount, RemainingAmount, Notes,
 CreatedByUserID, BranchID, WarehouseID, PaymentTypeID)
VALUES
(@InvoiceNumber, @SupplierID, @InvoiceDate, @TotalAmount, @PaidAmount, @RemainingAmount, @Notes,
 @CreatedByUserID, @BranchID, @WarehouseID, @PaymentTypeID);

SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@InvoiceNumber", invoice.InvoiceNumber);
                command.Parameters.AddWithValue("@SupplierID", invoice.SupplierID);
                command.Parameters.AddWithValue("@WarehouseID", invoice.WarehouseID);
                command.Parameters.AddWithValue("@InvoiceDate", invoice.InvoiceDate);
                command.Parameters.AddWithValue("@TotalAmount", invoice.TotalAmount);
                command.Parameters.AddWithValue("@PaidAmount", invoice.PaidAmount);
                command.Parameters.AddWithValue("@RemainingAmount", invoice.RemainingAmount);
                command.Parameters.AddWithValue("@Notes", (object)invoice.Notes ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedByUserID", invoice.CreatedByUserID);
                command.Parameters.AddWithValue("@BranchID", invoice.BranchID);

                command.Parameters.AddWithValue("@PaymentTypeID", invoice.PaymentTypeID);

                object result = command.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
    }
}