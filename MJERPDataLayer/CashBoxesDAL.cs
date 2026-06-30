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
   
    public class CashBoxesDAL
    {
        public static CashBoxBalanceDTO GetCashBoxBalance(int cashBoxID)
        {
            CashBoxBalanceDTO dto = null;

            string query = @"
    SELECT
        cb.CashBoxID,
        cb.CashBoxName,

        ISNULL
        (
            SUM
            (
                CASE
                    -- 🟢 In
                    WHEN FT.FinancialTransactionTypeID
                         IN (1,4,6,8,9)
                    THEN FT.Amount

                    -- 🔴 Out
                    WHEN FT.FinancialTransactionTypeID
                         IN (2,5,10,11)
                    THEN -FT.Amount

                    ELSE 0
                END
            ),
            0
        ) AS CurrentBalance

    FROM CashBoxes cb

    LEFT JOIN FinancialTransactions FT
        ON cb.CashBoxID = FT.CashBoxID

    WHERE cb.CashBoxID = @CashBoxID

    GROUP BY
        cb.CashBoxID,
        cb.CashBoxName";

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
                    new SqlCommand
                    (
                        query,
                        connection
                    )
                )
                {
                    command.Parameters.AddWithValue
                    (
                        "@CashBoxID",
                        cashBoxID
                    );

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
                            new CashBoxBalanceDTO();

                            dto.CashBoxID =
                                Convert.ToInt32
                                (
                                    reader["CashBoxID"]
                                );

                            dto.CashBoxName =
                                reader["CashBoxName"]
                                .ToString();

                            dto.CurrentBalance =
                                Convert.ToDecimal
                                (
                                    reader["CurrentBalance"]
                                );
                        }
                    }
                }
            }

            return dto;
        }
        public static List<CashBoxTransactionDTO>
GetCashInventoryOrStatement
(
    int? cashBoxID = null
)
        {
            List<CashBoxTransactionDTO> list =
                new List<CashBoxTransactionDTO>();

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
                    new SqlCommand
                    (
                        "sp_GetCashInventoryOrStatement",
                        connection
                    )
                )
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    if (cashBoxID.HasValue)
                    {
                        command.Parameters.AddWithValue
                        (
                            "@CashBoxID",
                            cashBoxID.Value
                        );
                    }
                    else
                    {
                        command.Parameters.AddWithValue
                        (
                            "@CashBoxID",
                            DBNull.Value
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
                            CashBoxTransactionDTO dto =
                                new CashBoxTransactionDTO();

                            // 🔒 Hidden

                            dto.CashBoxID =
                                Convert.ToInt32
                                (
                                    reader["CashBoxID"]
                                );

                            dto.FinancialTransactionID =
                                reader["FinancialTransactionID"]
                                != DBNull.Value
                                ?
                                Convert.ToInt32
                                (
                                    reader["FinancialTransactionID"]
                                )
                                :
                                (int?)null;

                            dto.ReferenceID =
                                reader["ReferenceID"]
                                != DBNull.Value
                                ?
                                Convert.ToInt32
                                (
                                    reader["ReferenceID"]
                                )
                                :
                                (int?)null;

                            // 👀 Visible

                            dto.CashBoxName =
                                reader["CashBoxName"]
                                .ToString();

                            dto.TransactionType =
                                reader["TransactionType"]
                                .ToString();

                            dto.Amount =
                                Convert.ToDecimal
                                (
                                    reader["Amount"]
                                );

                            dto.TransactionDate =
                                reader["TransactionDate"]
                                != DBNull.Value
                                ?
                                Convert.ToDateTime
                                (
                                    reader["TransactionDate"]
                                )
                                :
                                (DateTime?)null;

                            dto.UserName =
                                reader["UserName"]
                                .ToString();

                            dto.Notes =
                                reader["Notes"]
                                .ToString();

                            dto.IsActive =
                                Convert.ToBoolean
                                (
                                    reader["IsActive"]
                                );

                            list.Add(dto);
                        }
                    }
                }
            }

            return list;
        }
        public static List<CashBox> GetAllCashBoxes()
        {
            List<CashBox> cashBoxes = new List<CashBox>();

            string query = "SELECT * FROM CashBoxes";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cashBoxes.Add(new CashBox
                        {
                            CashBoxID = (int)reader["CashBoxID"],
                            CashBoxName = (string)reader["CashBoxName"],
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        });
                    }
                }
            }

            return cashBoxes;
        }

        public static CashBox GetCashBoxByID(int id)
        {
            CashBox cashBox = null;

            string query = @"SELECT * FROM CashBoxes
                             WHERE CashBoxID = @CashBoxID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CashBoxID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        cashBox = new CashBox
                        {
                            CashBoxID = (int)reader["CashBoxID"],
                            CashBoxName = (string)reader["CashBoxName"],
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        };
                    }
                }
            }

            return cashBox;
        }

        public static int Insert(CashBox cashBox)
        {
            string query = @"INSERT INTO CashBoxes
                            (CashBoxName, IsActive, CreatedDate)
                            VALUES
                            (@CashBoxName, @IsActive, @CreatedDate);
                            SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CashBoxName", cashBox.CashBoxName);
                command.Parameters.AddWithValue("@IsActive", cashBox.IsActive);
                command.Parameters.AddWithValue("@CreatedDate", cashBox.CreatedDate);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }

        public static bool Update(CashBox cashBox)
        {
            string query = @"UPDATE CashBoxes
                             SET CashBoxName = @CashBoxName
                             WHERE CashBoxID = @CashBoxID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CashBoxID", cashBox.CashBoxID);
                command.Parameters.AddWithValue("@CashBoxName", cashBox.CashBoxName);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        public static bool SetCashBoxActiveStatus(int cashBoxID, bool isActive)
        {
            string query = @"UPDATE CashBoxes
                             SET IsActive = @IsActive
                             WHERE CashBoxID = @CashBoxID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CashBoxID", cashBoxID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        public static bool CashBoxExistsByName(string name)
        {
            string query = @"SELECT 1
                             FROM CashBoxes
                             WHERE CashBoxName = @CashBoxName";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CashBoxName", name);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }

        public static bool CashBoxExistsByNameExceptID(string name, int cashBoxID)
        {
            string query = @"SELECT 1
                             FROM CashBoxes
                             WHERE CashBoxName = @CashBoxName
                             AND CashBoxID <> @CashBoxID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CashBoxName", name);
                command.Parameters.AddWithValue("@CashBoxID", cashBoxID);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }
    }
}
