using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;

namespace MJERPDataLayer
{
    public class InstallmentPaymentsDAL
    {
        // ================= GET ALL =================
            public static List<InstallmentPayment> GetAllPayments()
            {
                List<InstallmentPayment> list = new List<InstallmentPayment>();

                string query = "SELECT * FROM InstallmentPayments";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(Map(reader));
                        }
                    }
                }

                return list;
            }

            // ================= GET BY ID =================
            public static InstallmentPayment GetPaymentByID(int paymentID)
            {
                InstallmentPayment payment = null;

                string query = @"SELECT * FROM InstallmentPayments
                             WHERE InstallmentPaymentID = @PaymentID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PaymentID", paymentID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            payment = Map(reader);
                        }
                    }
                }

                return payment;
            }

            // ================= GET BY PLAN =================
            public static List<InstallmentPayment> GetPaymentsByPlan(int planID)
            {
                List<InstallmentPayment> list = new List<InstallmentPayment>();

                string query = @"SELECT * FROM InstallmentPayments
                             WHERE InstallmentPlanID = @PlanID
                             ORDER BY PaymentDate";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PlanID", planID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(Map(reader));
                        }
                    }
                }

                return list;
            }

            // ================= INSERT WITH TRANSACTION =================
            public static int Insert(
                InstallmentPayment payment,
                SqlConnection connection,
                SqlTransaction transaction)
            {
                string query = @"INSERT INTO InstallmentPayments
                (InstallmentPlanID, PaymentDate, Amount, Notes, CreatedByUserID)
                VALUES
                (@InstallmentPlanID, @PaymentDate, @Amount, @Notes, @CreatedByUserID);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@InstallmentPlanID", payment.InstallmentPlanID);
                    command.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
                    command.Parameters.AddWithValue("@Amount", payment.Amount);
                    command.Parameters.AddWithValue("@Notes", (object)payment.Notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CreatedByUserID", payment.CreatedByUserID);

                    object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }

            // ================= INSERT WITHOUT TRANSACTION =================
            public static int Insert(InstallmentPayment payment)
            {
                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            int id = Insert(payment, connection, transaction);

                            transaction.Commit();

                            return id;
                        }
                        catch
                        {
                            transaction.Rollback();
                            return -1;
                        }
                    }
                }
            }

            // ================= MAPPER =================
            private static InstallmentPayment Map(SqlDataReader reader)
            {
                return new InstallmentPayment
                {
                    InstallmentPaymentID = (int)reader["InstallmentPaymentID"],
                    InstallmentPlanID = (int)reader["InstallmentPlanID"],
                    PaymentDate = (DateTime)reader["PaymentDate"],
                    Amount = (decimal)reader["Amount"],
                    Notes = reader["Notes"] as string,
                    CreatedByUserID = (int)reader["CreatedByUserID"]
                };
            }
        }
    
}

