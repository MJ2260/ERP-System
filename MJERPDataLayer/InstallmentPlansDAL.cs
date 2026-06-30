using System;
using Entities;
using System.Collections.Generic;
using System.Data.SqlClient;


namespace MJERPDataLayer
{
    public class InstallmentPlansDAL
    {
        // ================= GET ALL =================
            public static List<InstallmentPlan> GetAllPlans()
            {
                List<InstallmentPlan> list = new List<InstallmentPlan>();

                string query = "SELECT * FROM InstallmentPlans";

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
            public static InstallmentPlan GetPlanByID(int planID)
            {
                InstallmentPlan plan = null;

                string query = @"SELECT * FROM InstallmentPlans
                             WHERE InstallmentPlanID = @PlanID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PlanID", planID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            plan = Map(reader);
                        }
                    }
                }

                return plan;
            }

            // ================= GET BY CUSTOMER =================
            public static List<InstallmentPlan> GetPlansByCustomer(int customerID)
            {
                List<InstallmentPlan> list = new List<InstallmentPlan>();

                string query = @"SELECT * FROM InstallmentPlans
                             WHERE CustomerID = @CustomerID
                             ORDER BY StartDate DESC";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerID", customerID);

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
                InstallmentPlan plan,
                SqlConnection connection,
                SqlTransaction transaction)
            {
            string query = @"INSERT INTO InstallmentPlans
(SalesInvoiceID, CustomerID, TotalAmount, DownPayment, RemainingAmount,
 MonthlyAmount, StartDate, Status, CreatedByUserID, has_down_payment)
VALUES
(@SalesInvoiceID, @CustomerID, @TotalAmount, @DownPayment, @RemainingAmount,
 @MonthlyAmount, @StartDate, @Status, @CreatedByUserID, @HasDownPayment);
SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@SalesInvoiceID", plan.SalesInvoiceID);
                    command.Parameters.AddWithValue("@CustomerID", plan.CustomerID);
                    command.Parameters.AddWithValue("@TotalAmount", plan.TotalAmount);
                    command.Parameters.AddWithValue("@DownPayment", plan.DownPayment);
                    command.Parameters.AddWithValue("@RemainingAmount", plan.RemainingAmount);
                    command.Parameters.AddWithValue("@MonthlyAmount", plan.MonthlyAmount);
                    command.Parameters.AddWithValue("@StartDate", plan.StartDate);
                    command.Parameters.AddWithValue("@Status", plan.Status);
                    command.Parameters.AddWithValue("@CreatedByUserID", plan.CreatedByUserID);
                   command.Parameters.AddWithValue("@HasDownPayment", plan.HasDownPayment);

                object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }

            // ================= APPLY PAYMENT (IMPORTANT 🔥) =================
            public static bool ApplyPayment(
                int planID,
                decimal amount,
                SqlConnection connection,
                SqlTransaction transaction)
            {
                string query = @"
                UPDATE InstallmentPlans
                SET 
                    RemainingAmount = RemainingAmount - @Amount,
                    Status = CASE 
                                WHEN RemainingAmount - @Amount <= 0 THEN 2
                                ELSE Status
                             END
                WHERE InstallmentPlanID = @PlanID
                AND RemainingAmount >= @Amount";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@PlanID", planID);
                    command.Parameters.AddWithValue("@Amount", amount);

                    int rows = command.ExecuteNonQuery();

                    return rows > 0;
                }
            }

            // ================= UPDATE STATUS =================
            public static bool UpdateStatus(
                int planID,
                int status,
                SqlConnection connection,
                SqlTransaction transaction)
            {
                string query = @"UPDATE InstallmentPlans
                             SET Status = @Status
                             WHERE InstallmentPlanID = @PlanID";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@PlanID", planID);
                    command.Parameters.AddWithValue("@Status", status);

                    int rows = command.ExecuteNonQuery();

                    return rows > 0;
                }
            }

            // ================= MAPPER =================
            private static InstallmentPlan Map(SqlDataReader reader)
            {
                return new InstallmentPlan
                {
                    InstallmentPlanID = (int)reader["InstallmentPlanID"],
                    SalesInvoiceID = (int)reader["SalesInvoiceID"],
                    CustomerID = (int)reader["CustomerID"],
                    TotalAmount = (decimal)reader["TotalAmount"],
                    DownPayment = (decimal)reader["DownPayment"],
                    RemainingAmount = (decimal)reader["RemainingAmount"],
                    MonthlyAmount = (decimal)reader["MonthlyAmount"],
                    StartDate = (DateTime)reader["StartDate"],
                    Status = (int)reader["Status"],
                    CreatedByUserID = (int)reader["CreatedByUserID"],
                     HasDownPayment = reader["has_down_payment"] != DBNull.Value
            ? (bool)reader["has_down_payment"]
            : false
                };
            }
        }
    }

