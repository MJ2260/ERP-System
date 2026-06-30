using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class ReferenceTypesDAL
    {
        public static List<ReferenceType> GetAllReferenceTypes()
        {
            List<ReferenceType> types = new List<ReferenceType>();

            string query = "select * from ReferenceTypes";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        types.Add(new ReferenceType
                        {
                            ReferenceTypeID = (int)reader["ReferenceTypeID"],
                            TypeName = (string)reader["TypeName"],
                            SourceTable = (string)reader["SourceTable"],
                            IsActive = (bool)reader["IsActive"]
                        });
                    }
                }
            }

            return types;
        }
        public static ReferenceType GetReferenceTypeByID(int id)
        {
            ReferenceType type = null;

            string query = @"select * from ReferenceTypes
                     where ReferenceTypeID = @ReferenceTypeID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ReferenceTypeID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        type = new ReferenceType
                        {
                            ReferenceTypeID = (int)reader["ReferenceTypeID"],
                            TypeName = (string)reader["TypeName"],
                            SourceTable = (string)reader["SourceTable"],
                            IsActive = (bool)reader["IsActive"]
                        };
                    }
                }
            }

            return type;
        }
        public static ReferenceType GetReferenceTypeByName(string name)
        {
            ReferenceType type = null;

            string query = @"select * from ReferenceTypes
                     where TypeName = @TypeName";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TypeName", name);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        type = new ReferenceType
                        {
                            ReferenceTypeID = (int)reader["ReferenceTypeID"],
                            TypeName = (string)reader["TypeName"],
                            SourceTable = (string)reader["SourceTable"],
                            IsActive = (bool)reader["IsActive"]
                        };
                    }
                }
            }

            return type;
        }
        public static int Insert(ReferenceType type)
        {
            string query = @"INSERT INTO ReferenceTypes
                    (TypeName, SourceTable, IsActive)
                    VALUES
                    (@TypeName, @SourceTable, @IsActive);
                    SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TypeName", type.TypeName);
                command.Parameters.AddWithValue("@SourceTable", type.SourceTable);
                command.Parameters.AddWithValue("@IsActive", type.IsActive);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }
        public static bool Update(ReferenceType type)
        {
            string query = @"UPDATE ReferenceTypes
                     SET TypeName = @TypeName,
                         SourceTable = @SourceTable
                     WHERE ReferenceTypeID = @ReferenceTypeID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ReferenceTypeID", type.ReferenceTypeID);
                command.Parameters.AddWithValue("@TypeName", type.TypeName);
                command.Parameters.AddWithValue("@SourceTable", type.SourceTable);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static bool SetReferenceTypeActiveStatus(int referenceTypeID, bool isActive)
        {
            string query = @"UPDATE ReferenceTypes
                     SET IsActive = @IsActive
                     WHERE ReferenceTypeID = @ReferenceTypeID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ReferenceTypeID", referenceTypeID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }

    }
}
