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
    public class SuppliersDAL
    {
   

        public static int
        GetSuppliersCount()
        {
            int count = 0;

            string query = @"
SELECT COUNT(*)
FROM Suppliers";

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
                    connection.Open();

                    object result =
                        command.ExecuteScalar();

                    if (result != null)
                    {
                        count =
                            Convert.ToInt32(result);
                    }
                }
            }

            return count;
        }

        public static TopSupplierDebtDTO
        GetTopSupplierDebt()
        {
            TopSupplierDebtDTO dto =
                new TopSupplierDebtDTO();

            string query = @"

SELECT TOP 1

    S.SupplierName,

    SUM
    (
        PI.RemainingAmount
    )
    AS TotalDebt

FROM Suppliers S

INNER JOIN PurchaseInvoices PI
    ON S.SupplierID =
       PI.SupplierID

GROUP BY

    S.SupplierID,
    S.SupplierName

ORDER BY
    TotalDebt DESC";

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
                    connection.Open();

                    using
                    (
                        SqlDataReader reader =
                        command.ExecuteReader()
                    )
                    {
                        if (reader.Read())
                        {
                            dto.SupplierName =
                                reader["SupplierName"]
                                .ToString();

                            dto.TotalDebt =
                                Convert.ToDecimal
                                (
                                    reader["TotalDebt"]
                                );
                        }
                    }
                }
            }

            return dto;
        }
        public static List<SupplierDTO>
        GetAllSuppliers(string search = null)
        {
            List<SupplierDTO> list =
                new List<SupplierDTO>();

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
                        "sp_GetAllSuppliers",
                        connection
                    )
                )
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    if
                    (
                        string.IsNullOrWhiteSpace
                        (
                            search
                        )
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
                            SupplierDTO dto =
                                new SupplierDTO();

                            dto.SupplierID =
                                Convert.ToInt32
                                (
                                    reader["SupplierID"]
                                );

                            dto.SupplierName =
                                reader["SupplierName"]
                                .ToString();

                            dto.Phone =
                                reader["Phone"]
                                .ToString();

                            dto.Address =
                                reader["Address"]
                                .ToString();

                            dto.Notes =
                                reader["Notes"]
                                .ToString();

                            dto.IsActive =
                                Convert.ToBoolean
                                (
                                    reader["IsActive"]
                                );

                            dto.IsActiveText =
                                reader["IsActiveText"]
                                .ToString();

                            dto.CreatedDate =
                                Convert.ToDateTime
                                (
                                    reader["CreatedDate"]
                                );

                            dto.CreatedByUserID =
                                Convert.ToInt32
                                (
                                    reader["CreatedByUserID"]
                                );

                            dto.CurrentBalance =
                                Convert.ToDecimal
                                (
                                    reader["CurrentBalance"]
                                );

                            if
                            (
                                reader["LastTransactionDate"]
                                != DBNull.Value
                            )
                            {
                                dto.LastTransactionDate =
                                    Convert.ToDateTime
                                    (
                                        reader["LastTransactionDate"]
                                    );
                            }

                            list.Add(dto);
                        }
                    }
                }
            }

            return list;
        }
        public static List<Supplier> GetAllSuppliers()
        {
            List<Supplier> suppliers = new List<Supplier>();

            string query = "SELECT * FROM Suppliers";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        suppliers.Add(new Supplier
                        {
                            SupplierID = (int)reader["SupplierID"],
                            SupplierName = (string)reader["SupplierName"],
                            Phone = reader["Phone"] as string,
                            Address = reader["Address"] as string,
                            Notes = reader["Notes"] as string,
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"],
                            CreatedByUserID = (int)reader["CreatedByUserID"]
                        });
                    }
                }
            }

            return suppliers;
        }
        public static Supplier GetSupplierByID(int id)
        {
            Supplier supplier = null;

            string query = @"SELECT * FROM Suppliers 
                             WHERE SupplierID = @SupplierID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@SupplierID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        supplier = new Supplier
                        {
                            SupplierID = (int)reader["SupplierID"],
                            SupplierName = (string)reader["SupplierName"],
                            Phone = reader["Phone"] as string,
                            Address = reader["Address"] as string,
                            Notes = reader["Notes"] as string,
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"],
                            CreatedByUserID = (int)reader["CreatedByUserID"]
                        };
                    }
                }
            }

            return supplier;
        }
        public static int Insert(Supplier supplier, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"INSERT INTO Suppliers
                    (SupplierName, Phone, Address, Notes, IsActive, CreatedDate, CreatedByUserID)
                    VALUES
                    (@SupplierName, @Phone, @Address, @Notes, @IsActive, @CreatedDate, @CreatedByUserID);
                    SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@SupplierName", supplier.SupplierName);
                command.Parameters.AddWithValue("@Phone", (object)supplier.Phone ?? DBNull.Value);
                command.Parameters.AddWithValue("@Address", (object)supplier.Address ?? DBNull.Value);
                command.Parameters.AddWithValue("@Notes", (object)supplier.Notes ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsActive", supplier.IsActive);
                command.Parameters.AddWithValue("@CreatedDate", supplier.CreatedDate);
                command.Parameters.AddWithValue("@CreatedByUserID", supplier.CreatedByUserID);

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }
        public static bool Update(Supplier supplier, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"UPDATE Suppliers
                     SET SupplierName = @SupplierName,
                         Phone = @Phone,
                         Address = @Address,
                         Notes = @Notes
                     WHERE SupplierID = @SupplierID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@SupplierID", supplier.SupplierID);
                command.Parameters.AddWithValue("@SupplierName", supplier.SupplierName);
                command.Parameters.AddWithValue("@Phone", (object)supplier.Phone ?? DBNull.Value);
                command.Parameters.AddWithValue("@Address", (object)supplier.Address ?? DBNull.Value);
                command.Parameters.AddWithValue("@Notes", (object)supplier.Notes ?? DBNull.Value);

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static bool SetSupplierActiveStatus(int supplierID, bool isActive)
        {
            string query = @"UPDATE Suppliers
                             SET IsActive = @IsActive
                             WHERE SupplierID = @SupplierID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@SupplierID", supplierID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
    }

   
}
