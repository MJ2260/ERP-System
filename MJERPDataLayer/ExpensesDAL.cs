using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class ExpensesDAL
    {
            // ================= GET ALL =================
            public static List<Expense> GetAllExpenses()
            {
                List<Expense> list = new List<Expense>();

                string query = "SELECT * FROM Expenses ORDER BY ExpenseDate DESC";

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
            public static Expense GetExpenseByID(int id)
            {
                Expense expense = null;

                string query = @"SELECT * FROM Expenses 
                             WHERE ExpenseID = @ExpenseID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExpenseID", id);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            expense = Map(reader);
                        }
                    }
                }

                return expense;
            }

            // ================= GET BY TYPE =================
            public static List<Expense> GetExpensesByType(int expenseTypeID)
            {
                List<Expense> list = new List<Expense>();

                string query = @"SELECT * FROM Expenses
                             WHERE ExpenseTypeID = @ExpenseTypeID
                             ORDER BY ExpenseDate DESC";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExpenseTypeID", expenseTypeID);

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
                Expense expense,
                SqlConnection connection,
                SqlTransaction transaction)
            {
                string query = @"INSERT INTO Expenses
                (ExpenseTypeID, Amount, ExpenseDate, Notes, CreatedByUserID)
                VALUES
                (@ExpenseTypeID, @Amount, @ExpenseDate, @Notes, @CreatedByUserID);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@ExpenseTypeID", expense.ExpenseTypeID);
                    command.Parameters.AddWithValue("@Amount", expense.Amount);
                    command.Parameters.AddWithValue("@ExpenseDate", expense.ExpenseDate);
                    command.Parameters.AddWithValue("@Notes", (object)expense.Notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CreatedByUserID", expense.CreatedByUserID);

                    object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }

            // ================= INSERT WITHOUT TRANSACTION =================
            public static int Insert(Expense expense)
            {
                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            int id = Insert(expense, connection, transaction);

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

            // ================= REVERSE WITH TRANSACTION =================
            public static int ReverseExpense(
                int expenseID,
                int userID,
                SqlConnection connection,
                SqlTransaction transaction)
            {
                string query = @"
                INSERT INTO Expenses
                (ExpenseTypeID, Amount, ExpenseDate, Notes, CreatedByUserID)
                SELECT 
                    ExpenseTypeID,
                    -Amount,
                    GETDATE(),
                    CONCAT('Reverse of ExpenseID=', ExpenseID),
                    @UserID
                FROM Expenses
                WHERE ExpenseID = @ExpenseID;

                SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@ExpenseID", expenseID);
                    command.Parameters.AddWithValue("@UserID", userID);

                    object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }

            // ================= REVERSE WITHOUT TRANSACTION =================
            public static int ReverseExpense(int expenseID, int userID)
            {
                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            int id = ReverseExpense(expenseID, userID, connection, transaction);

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
            private static Expense Map(SqlDataReader reader)
            {
                return new Expense
                {
                    ExpenseID = (int)reader["ExpenseID"],
                    ExpenseTypeID = (int)reader["ExpenseTypeID"],
                    Amount = (decimal)reader["Amount"],
                    ExpenseDate = (DateTime)reader["ExpenseDate"],
                    Notes = reader["Notes"] as string,
                    CreatedByUserID = (int)reader["CreatedByUserID"]
                };
            }
        }
    
}

