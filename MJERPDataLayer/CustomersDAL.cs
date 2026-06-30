using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Entities;
using Shared.DTOs;

namespace MJERPDataLayer
{

    public class CustomersDAL
    {

        public static int GetCustomersCount()
        {
            int count = 0;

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
            SELECT COUNT(*)
            FROM Customers
            WHERE CustomerID <> 1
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
                        count =
                            Convert.ToInt32(result);
                    }
                }
            }

            return count;
        }
        public static List<CustomerBalanceDTO>
    GetCustomersWithBalance
(
    string search = null
)
        {
            List<CustomerBalanceDTO> list =
                new List<CustomerBalanceDTO>();

            using (SqlConnection connection =
                new SqlConnection
                (
                    clsDataSettings.ConnectionString
                ))

            using (SqlCommand command =
                new SqlCommand
                (
                    "GetCustomersWithBalance",
                    connection
                ))
            {
                command.CommandType =
                    CommandType.StoredProcedure;

                if (string.IsNullOrWhiteSpace(search))
                {
                    command.Parameters.AddWithValue
                    (
                        "@Search",
                        DBNull.Value
                    );
                }
                else
                {
                    command.Parameters.AddWithValue
                    (
                        "@Search",
                        search
                    );
                }

                connection.Open();

                using (SqlDataReader reader =
                    command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new CustomerBalanceDTO
                        {
                            CustomerID =
                                (int)reader["CustomerID"],

                            FullName =
                                (string)reader["FullName"],

                            Phone =
                                reader["Phone"] == DBNull.Value
                                ? ""
                                : (string)reader["Phone"],

                            Address =
                                reader["Address"] == DBNull.Value
                                ? ""
                                : (string)reader["Address"],

                            CurrentBalance =
                                (decimal)reader["CurrentBalance"]
                        });
                    }
                }
            }

            return list;
        }
        public static List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            string query = "select * from Customers";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(new Customer
                        {
                            CustomerID = (int)reader["CustomerID"],

                            // معالجة النصوص: إذا كانت القيمة نل، نضع نصاً فارغاً ""
                            FullName = reader["FullName"] != DBNull.Value ? (string)reader["FullName"] : string.Empty,
                            Phone = reader["Phone"] != DBNull.Value ? (string)reader["Phone"] : string.Empty,
                            Address = reader["Address"] != DBNull.Value ? (string)reader["Address"] : string.Empty,
                            Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : string.Empty,

                            IsActive = (bool)reader["IsActive"],

                            // معالجة التاريخ: إذا كان نل، نضع القيمة الافتراضية للتاريخ
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime)reader["CreatedDate"] : DateTime.MinValue,

                            CreatedByUserID = (int)reader["CreatedByUserID"]
                        });
                    }
                }
            }
            return customers;
        }

        public static Customer GetCustomerByID(int id)
        {
            Customer customer = null;

            string query = @"select * from Customers where CustomerID = @CustomerID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CustomerID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        customer = new Customer
                        {
                            CustomerID = (int)reader["CustomerID"],

                            // معالجة القيم النصية
                            FullName = reader["FullName"] != DBNull.Value ? (string)reader["FullName"] : string.Empty,
                            Phone = reader["Phone"] != DBNull.Value ? (string)reader["Phone"] : string.Empty,
                            Address = reader["Address"] != DBNull.Value ? (string)reader["Address"] : string.Empty,
                            Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : string.Empty,

                            IsActive = (bool)reader["IsActive"],

                            // معالجة التاريخ
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime)reader["CreatedDate"] : DateTime.MinValue,

                            CreatedByUserID = (int)reader["CreatedByUserID"]
                        };
                    }
                }
            }

            return customer;
        }
        public static int Insert(Customer customer, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"INSERT INTO Customers
                    (FullName, Phone, Address, Notes, IsActive, CreatedDate, CreatedByUserID)
                    VALUES
                    (@FullName, @Phone, @Address, @Notes, @IsActive, @CreatedDate, @CreatedByUserID);
                    SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@FullName", customer.FullName);
                command.Parameters.AddWithValue("@Phone", (object)customer.Phone ?? DBNull.Value);
                command.Parameters.AddWithValue("@Address", (object)customer.Address ?? DBNull.Value);
                command.Parameters.AddWithValue("@Notes", (object)customer.Notes ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsActive", customer.IsActive);
                command.Parameters.AddWithValue("@CreatedDate", customer.CreatedDate);
                command.Parameters.AddWithValue("@CreatedByUserID", customer.CreatedByUserID);

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }

        public static bool Update(Customer customer, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"UPDATE Customers
                     SET FullName = @FullName,
                         Phone = @Phone,
                         Address = @Address,
                         Notes = @Notes
                     WHERE CustomerID = @CustomerID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
                command.Parameters.AddWithValue("@FullName", customer.FullName);
                command.Parameters.AddWithValue("@Phone", (object)customer.Phone ?? DBNull.Value);
                command.Parameters.AddWithValue("@Address", (object)customer.Address ?? DBNull.Value);
                command.Parameters.AddWithValue("@Notes", (object)customer.Notes ?? DBNull.Value);

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        public static bool SetCustomerActiveStatus(int customerID, bool isActive)
        {
            string query = @"UPDATE Customers
                             SET IsActive = @IsActive
                             WHERE CustomerID = @CustomerID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CustomerID", customerID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        public static List<CustomerDTO>GetCustomers( string search = null)
        {
            List<CustomerDTO> list = new List<CustomerDTO>();

            using
            (SqlConnection connection =new SqlConnection(clsDataSettings.ConnectionString))
            {
                using
                (
                    SqlCommand command =
                    new SqlCommand
                    (
                        "sp_GetCustomers",
                        connection
                    )
                )
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    if
                    (
                        string.IsNullOrWhiteSpace(search)
                    )
                    {
                        command.Parameters.AddWithValue
                        (
                            "@Search",
                            DBNull.Value
                        );
                    }
                    else
                    {
                        command.Parameters.AddWithValue
                        (
                            "@Search",
                            search
                        );
                    }

                    connection.Open();

                    using
                    (
                        SqlDataReader reader =
                        command.ExecuteReader()
                    )
                    {
                        while (reader.Read())
                        {
                            CustomerDTO dto =
                                new CustomerDTO();

                            // 🔒 Hidden

                            dto.CustomerID =
                                Convert.ToInt32
                                (
                                    reader["CustomerID"]
                                );

                            // 👀 Visible

                            dto.FullName =
                                reader["FullName"]
                                .ToString();

                            dto.Phone =
                                reader["Phone"]
                                .ToString();

                            dto.Address =
                                reader["Address"]
                                .ToString();

                            dto.CurrentDebt =
                                Convert.ToDecimal
                                (
                                    reader["CurrentDebt"]
                                );

                            dto.LastTransactionDate =
                                reader["LastTransactionDate"]
                                != DBNull.Value
                                ?
                                Convert.ToDateTime
                                (
                                    reader["LastTransactionDate"]
                                )
                                :
                                (DateTime?)null;

                            list.Add(dto);
                        }
                    }
                }
            }

            return list;
        }
        public static decimal
 GetTotalCustomersDebt()
        {
            decimal totalDebt = 0;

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
                    command.Connection =
                        connection;

                    command.CommandText =
                    @"SELECT

    ISNULL
    (
        SUM(CurrentBalance),
        0
    ) AS TotalCustomersDebt

FROM
(
    SELECT

        CustomerID,

        SUM
        (
            CASE

                -- بيع آجل

                WHEN FinancialTransactionTypeID = 7
                THEN Amount

                -- قبض زبون

                WHEN FinancialTransactionTypeID = 8
                THEN -Amount

                -- مرتجع بيع آجل

                WHEN FinancialTransactionTypeID = 3
                     AND CashBoxID = 0
                THEN -Amount

                -- إرجاع مبلغ للزبون

                WHEN FinancialTransactionTypeID = 11
                THEN Amount

                ELSE 0

            END
        ) AS CurrentBalance

    FROM FinancialTransactions

    WHERE CustomerID IS NOT NULL

    GROUP BY CustomerID

) X

WHERE CurrentBalance > 0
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
                        totalDebt =
                            Convert.ToDecimal(result);
                    }
                }
            }

            // 🚫 Prevent Negative Debt

            if (totalDebt < 0)
                totalDebt = 0;

            return totalDebt;
        }
        public static decimal
GetCustomerDebt
(
    int customerID
)
        {
            decimal debt = 0;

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
                    command.Connection =
                        connection;

                    command.CommandText =
                    @"
            SELECT

                ISNULL
                (
                    SUM
                    (
                        CASE

                            -- 🟢 بيع آجل

                            WHEN FinancialTransactionTypeID = 7
                            THEN Amount

                            -- 🔴 قبض زبون

                            WHEN FinancialTransactionTypeID = 8
                            THEN Amount * -1

                            -- 🔴 مرتجع بيع آجل

                            WHEN FinancialTransactionTypeID = 3
                                 AND CashBoxID = 0
                            THEN Amount * -1

                            ELSE 0

                        END
                    ),
                    0
                )

            FROM FinancialTransactions

            WHERE CustomerID = @CustomerID
            ";

                    command.Parameters.AddWithValue
                    (
                        "@CustomerID",
                        customerID
                    );

                    connection.Open();

                    object result =
                        command.ExecuteScalar();

                    if
                    (
                        result != null &&
                        result != DBNull.Value
                    )
                    {
                        debt =
                            Convert.ToDecimal(result);
                    }
                }
            }

            return debt;
        }
        public static TopDebtCustomerDTO
GetTopDebtCustomer()
        {
            TopDebtCustomerDTO dto = null;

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
                    @"SELECT TOP 1

    C.FullName,

    ISNULL
    (
        SUM
        (
            CASE

                WHEN FT.FinancialTransactionTypeID = 7
                THEN FT.Amount

                WHEN FT.FinancialTransactionTypeID = 8
                THEN -FT.Amount

                WHEN FT.FinancialTransactionTypeID = 3
                THEN -FT.Amount

                WHEN FT.FinancialTransactionTypeID = 11
                THEN FT.Amount

                ELSE 0

            END
        ),
        0
    ) AS CurrentDebt

FROM Customers C

LEFT JOIN FinancialTransactions FT
    ON C.CustomerID = FT.CustomerID

WHERE C.CustomerID <> 1

GROUP BY
    C.CustomerID,
    C.FullName

ORDER BY CurrentDebt DESC
            ";

                    connection.Open();

                    using
                    (
                        SqlDataReader reader =
                        command.ExecuteReader()
                    )
                    {
                        if (reader.Read())
                        {
                            dto =
                                new TopDebtCustomerDTO();

                            dto.FullName =
                                reader["FullName"]
                                .ToString();

                            dto.CurrentDebt =
                                Convert.ToDecimal
                                (
                                    reader["CurrentDebt"]
                                );
                        }
                    }
                }
            }

            return dto;
        }

    }

}
