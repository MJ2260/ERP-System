using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;

namespace MJERPDataLayer
{
    public class FinancialTransactionTypesDAL
    {
            public static List<FinancialTransactionType> GetAllFinancialTransactionTypes()
            {
                List<FinancialTransactionType> types = new List<FinancialTransactionType>();

                string query = "SELECT * FROM FinancialTransactionTypes";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            types.Add(new FinancialTransactionType
                            {
                                FinancialTransactionTypeID = (int)reader["FinancialTransactionTypeID"],
                                TypeName = (string)reader["TypeName"],
                                AffectDirection = (int)reader["AffectDirection"],
                                RequiresReference = (bool)reader["RequiresReference"], // ✅ جديد
                                IsActive = (bool)reader["IsActive"]
                            });
                        }
                    }
                }

                return types;
            }

            public static FinancialTransactionType GetFinancialTransactionTypeByID(int id)
            {
                FinancialTransactionType type = null;

                string query = @"SELECT * FROM FinancialTransactionTypes
                     WHERE FinancialTransactionTypeID = @ID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", id);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            type = new FinancialTransactionType
                            {
                                FinancialTransactionTypeID = (int)reader["FinancialTransactionTypeID"],
                                TypeName = (string)reader["TypeName"],
                                AffectDirection = (int)reader["AffectDirection"],
                                RequiresReference = (bool)reader["RequiresReference"], // ✅ جديد
                                IsActive = (bool)reader["IsActive"]
                            };
                        }
                    }
                }

                return type;
            }

            public static bool FinancialTransactionTypeExistsByName(string name)
            {
                string query = @"SELECT 1 
                     FROM FinancialTransactionTypes
                     WHERE TypeName = @TypeName";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TypeName", name);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result != null;
                }
            }

            public static bool FinancialTransactionTypeExistsByNameExceptID(string name, int id)
            {
                string query = @"SELECT 1
                     FROM FinancialTransactionTypes
                     WHERE TypeName = @TypeName
                     AND FinancialTransactionTypeID <> @ID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TypeName", name);
                    command.Parameters.AddWithValue("@ID", id);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result != null;
                }
            }

            public static int Insert(FinancialTransactionType type)
            {
                string query = @"INSERT INTO FinancialTransactionTypes
                    (TypeName, AffectDirection, RequiresReference, IsActive)
                    VALUES
                    (@TypeName, @AffectDirection, @RequiresReference, @IsActive);
                    SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TypeName", type.TypeName);
                    command.Parameters.AddWithValue("@AffectDirection", type.AffectDirection);
                    command.Parameters.AddWithValue("@RequiresReference", type.RequiresReference);
                    command.Parameters.AddWithValue("@IsActive", type.IsActive);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int newID))
                        return newID;

                    return -1;
                }
            }

            public static bool Update(FinancialTransactionType type)
            {
                string query = @"UPDATE FinancialTransactionTypes
                     SET TypeName = @TypeName,
                         AffectDirection = @AffectDirection,
                         RequiresReference = @RequiresReference
                     WHERE FinancialTransactionTypeID = @ID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", type.FinancialTransactionTypeID);
                    command.Parameters.AddWithValue("@TypeName", type.TypeName);
                    command.Parameters.AddWithValue("@AffectDirection", type.AffectDirection);
                    command.Parameters.AddWithValue("@RequiresReference", type.RequiresReference);

                    connection.Open();

                    int rows = command.ExecuteNonQuery();

                    return rows > 0;
                }
            }

            public static bool SetFinancialTransactionTypeActiveStatus(int id, bool isActive)
            {
                string query = @"UPDATE FinancialTransactionTypes
                     SET IsActive = @IsActive
                     WHERE FinancialTransactionTypeID = @ID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", id);
                    command.Parameters.AddWithValue("@IsActive", isActive);

                    connection.Open();

                    int rows = command.ExecuteNonQuery();

                    return rows > 0;
                }
            }




    }
}
