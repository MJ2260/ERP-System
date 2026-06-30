using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class MovementTypesDAL
    {
        public static List<MovementType> GetAllMovementTypes()
        {
            List<MovementType> types = new List<MovementType>();

            string query = "select * from MovementTypes";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        types.Add(new MovementType
                        {
                            MovementTypeID = (int)reader["MovementTypeID"],
                            TypeName = (string)reader["TypeName"],
                            AffectDirection = (int)reader["AffectDirection"],
                            IsActive = (bool)reader["IsActive"]
                        });
                    }
                }
            }

            return types;
        }
        public static MovementType GetMovementTypeByID(int id)
        {
            MovementType type = null;

            string query = @"select * from MovementTypes
                     where MovementTypeID = @MovementTypeID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@MovementTypeID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        type = new MovementType
                        {
                            MovementTypeID = (int)reader["MovementTypeID"],
                            TypeName = (string)reader["TypeName"],
                            AffectDirection = (int)reader["AffectDirection"],
                            IsActive = (bool)reader["IsActive"]
                        };
                    }
                }
            }

            return type;
        }
        public static MovementType GetMovementTypeByName(string name)
        {
            MovementType type = null;

            string query = @"select * from MovementTypes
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
                        type = new MovementType
                        {
                            MovementTypeID = (int)reader["MovementTypeID"],
                            TypeName = (string)reader["TypeName"],
                            AffectDirection = (int)reader["AffectDirection"],
                            IsActive = (bool)reader["IsActive"]
                        };
                    }
                }
            }

            return type;
        }
        public static int Insert(MovementType type)
        {
            string query = @"INSERT INTO MovementTypes
                    (TypeName, AffectDirection, IsActive)
                    VALUES
                    (@TypeName, @AffectDirection, @IsActive);
                    SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TypeName", type.TypeName);
                command.Parameters.AddWithValue("@AffectDirection", type.AffectDirection);
                command.Parameters.AddWithValue("@IsActive", type.IsActive);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }
        public static bool Update(MovementType type)
        {
            string query = @"UPDATE MovementTypes
                     SET TypeName = @TypeName,
                         AffectDirection = @AffectDirection
                     WHERE MovementTypeID = @MovementTypeID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@MovementTypeID", type.MovementTypeID);
                command.Parameters.AddWithValue("@TypeName", type.TypeName);
                command.Parameters.AddWithValue("@AffectDirection", type.AffectDirection);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static bool SetMovementTypeActiveStatus(int movementTypeID, bool isActive)
        {
            string query = @"UPDATE MovementTypes
                     SET IsActive = @IsActive
                     WHERE MovementTypeID = @MovementTypeID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@MovementTypeID", movementTypeID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
    }
}
