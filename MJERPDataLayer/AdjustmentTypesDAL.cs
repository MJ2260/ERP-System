using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class AdjustmentTypesDAL
    {
        public static List<AdjustmentType> GetAll()
        {
            List<AdjustmentType> list = new List<AdjustmentType>();

            string query = "SELECT * FROM AdjustmentTypes";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new AdjustmentType
                        {
                            AdjustmentTypeID = (int)reader["AdjustmentTypeID"],
                            TypeName = (string)reader["TypeName"],
                            IsActive = (bool)reader["IsActive"]
                        });
                    }
                }
            }

            return list;
        }

        public static AdjustmentType GetByID(int id)
        {
            AdjustmentType type = null;

            string query = @"SELECT * FROM AdjustmentTypes
                             WHERE AdjustmentTypeID = @AdjustmentTypeID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@AdjustmentTypeID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        type = new AdjustmentType
                        {
                            AdjustmentTypeID = (int)reader["AdjustmentTypeID"],
                            TypeName = (string)reader["TypeName"],
                            IsActive = (bool)reader["IsActive"]
                        };
                    }
                }
            }

            return type;
        }

        public static bool ExistsByName(string name)
        {
            string query = @"SELECT 1 FROM AdjustmentTypes WHERE TypeName = @Name";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Name", name);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }

        public static int Insert(AdjustmentType type)
        {
            string query = @"INSERT INTO AdjustmentTypes (TypeName, IsActive)
                             VALUES (@TypeName, @IsActive);
                             SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TypeName", type.TypeName);
                command.Parameters.AddWithValue("@IsActive", type.IsActive);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }
    }
}
