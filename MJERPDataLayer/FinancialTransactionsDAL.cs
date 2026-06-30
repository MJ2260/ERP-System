using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Entities;
using Shared.DTOs;

namespace MJERPDataLayer
{
    public class FinancialTransactionsDAL
    {
        public static decimal GetTotalLiquidity()
        {
            decimal totalLiquidity = 0;

            using
            (
                SqlConnection connection =
                new SqlConnection
                (
                    clsDataSettings.ConnectionString
                )
            )
            {
                using
                (
                    SqlCommand command =
                    new SqlCommand()
                )
                {
                    command.Connection = connection;

                    command.CommandText =
                    @"
            SELECT

                ISNULL
                (
                    SUM
                    (
                        CASE

                            -- 🟢 Incoming Cash

                            WHEN FinancialTransactionTypeID
                                 IN (1,4,6,8,9)

                            THEN Amount

                            -- 🔴 Outgoing Cash

                            WHEN FinancialTransactionTypeID
                                 IN (2,3,5,10)

                            THEN -Amount

                            ELSE 0

                        END
                    ),
                    0
                )

            FROM FinancialTransactions

            WHERE CashBoxID <> 0
            ";

                    connection.Open();

                    object result =
                        command.ExecuteScalar();

                    if
                    (
                        result != null &&
                        result != DBNull.Value
                    )
                    {
                        totalLiquidity =
                            Convert.ToDecimal(result);
                    }
                }
            }

            return totalLiquidity;
        }
        public static decimal GetTotalExpenses()
        {
            decimal totalExpenses = 0;

            using
            (
                SqlConnection connection =
                new SqlConnection
                (
                    clsDataSettings.ConnectionString
                )
            )
            {
                using
                (
                    SqlCommand command =
                    new SqlCommand()
                )
                {
                    command.Connection = connection;

                    command.CommandText =
                    @"
            SELECT

                ISNULL
                (
                    SUM(Amount),
                    0
                )

            FROM FinancialTransactions

            WHERE FinancialTransactionTypeID = 5
            ";

                    connection.Open();

                    object result =
                        command.ExecuteScalar();

                    if
                    (
                        result != null &&
                        result != DBNull.Value
                    )
                    {
                        totalExpenses =
                            Convert.ToDecimal(result);
                    }
                }
            }

            return totalExpenses;
        }
        public static decimal GetCashBoxBalance(int cashBoxID)
        {
            decimal balance = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                {
                    // نحدد اسم الستورد بروسيجر اللي سويناه بالـ SQL
                    using (SqlCommand command = new SqlCommand("sp_GetCashBoxesBalance", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // نمرر الأيدي الخاص بالصندوق
                        command.Parameters.AddWithValue("@CashBoxID", cashBoxID);

                        connection.Open();

                        // بما أن البروسيجر يرجع جدول، نستخدم ExecuteReader أو نعدل البروسيجر ليرجع قيمة واحدة
                        // لكن الأفضل هنا نستخدم ExecuteReader لجلب القيمة من عمود CurrentBalance
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                balance = reader["CurrentBalance"] != DBNull.Value ?
                                          Convert.ToDecimal(reader["CurrentBalance"]) : 0;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // يفضل تسجيل الخطأ هنا (Logging)
                balance = 0;
            }

            return balance;
        }

        public static List<FinancialTransactionDTO>
    GetFinancialTransactions
(
    int? financialTransactionTypeID = null,
    int? cashBoxID = null
)
        {
            List<FinancialTransactionDTO> list =
                new List<FinancialTransactionDTO>();

            using (SqlConnection connection =
                new SqlConnection
                (
                    clsDataSettings.ConnectionString
                ))

            using (SqlCommand command =
                new SqlCommand
                (
                    "GetFinancialTransactions",
                    connection
                ))
            {
                command.CommandType =
                    CommandType.StoredProcedure;

                if (financialTransactionTypeID == null)
                {
                    command.Parameters.AddWithValue
                    (
                        "@FinancialTransactionTypeID",
                        DBNull.Value
                    );
                }
                else
                {
                    command.Parameters.AddWithValue
                    (
                        "@FinancialTransactionTypeID",
                        financialTransactionTypeID
                    );
                }

                if (cashBoxID == null)
                {
                    command.Parameters.AddWithValue
                    (
                        "@CashBoxID",
                        DBNull.Value
                    );
                }
                else
                {
                    command.Parameters.AddWithValue
                    (
                        "@CashBoxID",
                        cashBoxID
                    );
                }

                connection.Open();

                using (SqlDataReader reader =
                    command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new FinancialTransactionDTO
                        {
                            // 🔒 IDs

                            FinancialTransactionID =
                                (int)reader["FinancialTransactionID"],

                            FinancialTransactionTypeID =
                                (int)reader["FinancialTransactionTypeID"],

                            CashBoxID =
                                (int)reader["CashBoxID"],

                            UserID =
                                (int)reader["UserID"],

                            ReferenceID =
                                reader["ReferenceID"] == DBNull.Value
                                ? null
                                : (int?)reader["ReferenceID"],

                            CustomerID =
                                reader["CustomerID"] == DBNull.Value
                                ? null
                                : (int?)reader["CustomerID"],

                            // 👀 Display

                            TypeName =
                                (string)reader["TypeName"],

                            Amount =
                                (decimal)reader["Amount"],

                            CashBoxName =
                                (string)reader["CashBoxName"],

                            Username =
                                (string)reader["Username"],

                            TransactionDate =
                                (DateTime)reader["TransactionDate"],

                            Notes =
                                reader["Notes"] == DBNull.Value
                                ? ""
                                : (string)reader["Notes"],

                            // 🔥 Direction

                            AffectDirection =
                                (int)reader["AffectDirection"]
                        });
                    }
                }
            }

            return list;
        }
        public static decimal GetCustomerBalance(int customerID)
        {
            string query = @"SELECT 
                        ISNULL(SUM(ft.Amount * ftt.AffectDirection), 0)
                     FROM FinancialTransactions ft
                     INNER JOIN FinancialTransactionTypes ftt
                        ON ft.FinancialTransactionTypeID = ftt.FinancialTransactionTypeID
                     WHERE ft.CustomerID = @CustomerID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CustomerID", customerID);

                connection.Open();

                object value = command.ExecuteScalar();

                if (value != null && value != DBNull.Value)
                    return Convert.ToDecimal(value);

                return 0;
            }
        }
        public static List<FinancialTransaction> GetAllFinancialTransactions()
            {
                List<FinancialTransaction> list = new List<FinancialTransaction>();

                string query = "SELECT * FROM FinancialTransactions";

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


            public static FinancialTransaction GetFinancialTransactionByID(int id)
            {
                FinancialTransaction transaction = null;

                string query = @"SELECT * FROM FinancialTransactions
                             WHERE FinancialTransactionID = @FinancialTransactionID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FinancialTransactionID", id);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            transaction = Map(reader);
                        }
                    }
                }

                return transaction;
            }


            public static List<FinancialTransaction> GetTransactionsByCashBox(int cashBoxID)
            {
                List<FinancialTransaction> list = new List<FinancialTransaction>();

                string query = @"SELECT * FROM FinancialTransactions
                             WHERE CashBoxID = @CashBoxID
                             ORDER BY TransactionDate";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CashBoxID", cashBoxID);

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


            public static List<FinancialTransaction> GetTransactionsByReference(int referenceTypeID, int referenceID)
            {
                List<FinancialTransaction> list = new List<FinancialTransaction>();

                string query = @"SELECT * FROM FinancialTransactions
                             WHERE ReferenceTypeID = @ReferenceTypeID
                             AND ReferenceID = @ReferenceID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ReferenceTypeID", referenceTypeID);
                    command.Parameters.AddWithValue("@ReferenceID", referenceID);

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
                FinancialTransaction transaction,
                SqlConnection connection,
                SqlTransaction sqlTransaction)
            {
                string query = @"INSERT INTO FinancialTransactions
            (CashBoxID, TransactionDate, Amount, ReferenceID, ReferenceTypeID,
             Notes, CreatedByUserID, FinancialTransactionTypeID, CustomerID)
            VALUES
            (@CashBoxID, @TransactionDate, @Amount, @ReferenceID, @ReferenceTypeID,
             @Notes, @CreatedByUserID, @FinancialTransactionTypeID, @CustomerID);
            SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection, sqlTransaction))
                {
                    command.Parameters.AddWithValue("@CashBoxID", transaction.CashBoxID);
                    command.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate);
                    command.Parameters.AddWithValue("@Amount", transaction.Amount);
                    command.Parameters.AddWithValue("@ReferenceID", (object)transaction.ReferenceID ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ReferenceTypeID", (object)transaction.ReferenceTypeID ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Notes", (object)transaction.Notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CreatedByUserID", transaction.CreatedByUserID);
                    command.Parameters.AddWithValue("@FinancialTransactionTypeID", transaction.FinancialTransactionTypeID);
                command.Parameters.AddWithValue("@CustomerID", (object)transaction.CustomerID ?? DBNull.Value);
                object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }


            // ================= INSERT WITHOUT TRANSACTION =================
            public static int Insert(FinancialTransaction transaction)
            {
                string query = @"INSERT INTO FinancialTransactions
            (CashBoxID, TransactionDate, Amount, ReferenceID, ReferenceTypeID,
             Notes, CreatedByUserID, FinancialTransactionTypeID, CustomerID)
            VALUES
            (@CashBoxID, @TransactionDate, @Amount, @ReferenceID, @ReferenceTypeID,
             @Notes, @CreatedByUserID, @FinancialTransactionTypeID, @CustomerID);
            SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CashBoxID", transaction.CashBoxID);
                    command.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate);
                    command.Parameters.AddWithValue("@Amount", transaction.Amount);
                    command.Parameters.AddWithValue("@ReferenceID", (object)transaction.ReferenceID ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ReferenceTypeID", (object)transaction.ReferenceTypeID ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Notes", (object)transaction.Notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CreatedByUserID", transaction.CreatedByUserID);
                    command.Parameters.AddWithValue("@FinancialTransactionTypeID", transaction.FinancialTransactionTypeID);
                    command.Parameters.AddWithValue("@CustomerID", (object)transaction.CustomerID ?? DBNull.Value);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }


            // ================= MAPPER =================
            private static FinancialTransaction Map(SqlDataReader reader)
            {
                return new FinancialTransaction
                {
                    FinancialTransactionID = (int)reader["FinancialTransactionID"],
                    CashBoxID = (int)reader["CashBoxID"],
                    TransactionDate = (DateTime)reader["TransactionDate"],
                    Amount = (decimal)reader["Amount"],
                    ReferenceID = reader["ReferenceID"] as int?,
                    ReferenceTypeID = reader["ReferenceTypeID"] as int?,
                    Notes = reader["Notes"] as string,
                    CreatedByUserID = (int)reader["CreatedByUserID"],
                    FinancialTransactionTypeID = (int)reader["FinancialTransactionTypeID"],
                    CustomerID = (int)reader["CustomerID"]
                };
            }
        }
    

}



