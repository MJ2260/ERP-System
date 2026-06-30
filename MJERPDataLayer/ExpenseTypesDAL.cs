using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class ExpenseTypesDAL
    {
            public static List<ExpenseType> GetAllExpenseTypes()
        {
            List<ExpenseType> list = new List<ExpenseType>();

            string query = "SELECT * FROM ExpenseTypes";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new ExpenseType
                        {
                            ExpenseTypeID = (int)reader["ExpenseTypeID"],
                            Name = (string)reader["Name"],
                            IsActive = (bool)reader["IsActive"]
                        });
                    }
                }
            }

            return list;
        }

        public static ExpenseType GetExpenseTypeByName(string name)
        {
            ExpenseType type = null;

            string query = @"SELECT * FROM ExpenseTypes WHERE Name = @Name";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Name", name);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        type = new ExpenseType
                        {
                            ExpenseTypeID = (int)reader["ExpenseTypeID"],
                            Name = (string)reader["Name"],
                            IsActive = (bool)reader["IsActive"]
                        };
                    }
                }
            }

            return type;
        }
        public static ExpenseType GetExpenseTypeByID(int id)
            {
                ExpenseType type = null;

                string query = @"SELECT * FROM ExpenseTypes 
                             WHERE ExpenseTypeID = @ExpenseTypeID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExpenseTypeID", id);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            type = new ExpenseType
                            {
                                ExpenseTypeID = (int)reader["ExpenseTypeID"],
                                Name = (string)reader["Name"],
                                IsActive = (bool)reader["IsActive"]
                            };
                        }
                    }
                }

                return type;
            }

            public static int Insert(ExpenseType type)
            {
                string query = @"INSERT INTO ExpenseTypes (Name, IsActive)
                             VALUES (@Name, @IsActive);
                             SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", type.Name);
                    command.Parameters.AddWithValue("@IsActive", type.IsActive);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int newID))
                        return newID;

                    return -1;
                }
            }

            public static bool Update(ExpenseType type)
            {
                string query = @"UPDATE ExpenseTypes
                             SET Name = @Name,
                                 IsActive = @IsActive
                             WHERE ExpenseTypeID = @ExpenseTypeID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExpenseTypeID", type.ExpenseTypeID);
                    command.Parameters.AddWithValue("@Name", type.Name);
                    command.Parameters.AddWithValue("@IsActive", type.IsActive);

                    connection.Open();

                    int rows = command.ExecuteNonQuery();

                    return rows > 0;
                }
            }

            public static bool SetActiveStatus(int id, bool isActive)
            {
                string query = @"UPDATE ExpenseTypes
                             SET IsActive = @IsActive
                             WHERE ExpenseTypeID = @ExpenseTypeID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExpenseTypeID", id);
                    command.Parameters.AddWithValue("@IsActive", isActive);

                    connection.Open();

                    int rows = command.ExecuteNonQuery();

                    return rows > 0;
                }
            }
        
    }
}

