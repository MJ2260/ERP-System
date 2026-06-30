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
    public class CategoriesDAL
    {
        public static List<VariantGridDto> GetProductsByCategory(string categoryName)
        {
            List<VariantGridDto> list = new List<VariantGridDto>();

            using (SqlConnection con = new SqlConnection(clsDataSettings.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("GetProductsByCategory", con);

                // 🔥 هذا أهم سطر
                cmd.CommandType = CommandType.StoredProcedure;

                // parameter
                cmd.Parameters.AddWithValue("@CategoryName", categoryName);

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        VariantGridDto dto = new VariantGridDto();

                        dto.VariantID = (int)reader["VariantID"];
                        dto.UnitID = (int)reader["UnitID"];
                        dto.UnitName = (string)reader["UnitName"];
                        dto.Barcode = reader["Barcode"]?.ToString();
                        dto.ProductVName = reader["VariantName"].ToString();
                        dto.Price = Convert.ToDecimal(reader["SalePrice"]);

                        list.Add(dto);
                    }

                }
            }

            return list;
        }

        public static List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();

            string query = "SELECT * FROM Categories";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            CategoryID = (int)reader["CategoryID"],
                            CategoryName = (string)reader["CategoryName"],
                            Description = reader["Description"] as string,
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        });
                    }
                }
            }

            return categories;
        }
        public static Category GetCategoryByID(int id)
        {
            Category category = null;

            string query = @"SELECT * FROM Categories
                     WHERE CategoryID = @CategoryID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoryID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        category = new Category
                        {
                            CategoryID = (int)reader["CategoryID"],
                            CategoryName = (string)reader["CategoryName"],
                            Description = reader["Description"] as string,
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        };
                    }
                }
            }

            return category;
        }
        public static int Insert(Category category)
        {
            string query = @"INSERT INTO Categories
                    (CategoryName, Description, IsActive, CreatedDate)
                    VALUES
                    (@CategoryName, @Description, @IsActive, @CreatedDate);
                    SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                command.Parameters.AddWithValue("@Description", (object)category.Description ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsActive", category.IsActive);
                command.Parameters.AddWithValue("@CreatedDate", category.CreatedDate);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }
        public static bool Update(Category category)
        {
            string query = @"UPDATE Categories
                     SET CategoryName = @CategoryName,
                         Description = @Description
                     WHERE CategoryID = @CategoryID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoryID", category.CategoryID);
                command.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                command.Parameters.AddWithValue("@Description", (object)category.Description ?? DBNull.Value);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static bool SetCategoryActiveStatus(int categoryID, bool isActive)
        {
            string query = @"UPDATE Categories
                     SET IsActive = @IsActive
                     WHERE CategoryID = @CategoryID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoryID", categoryID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static Category GetCategoryByName(string categoryName)
        {
            Category category = null;

            string query = @"SELECT * FROM Categories
                     WHERE CategoryName = @CategoryName";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoryName", categoryName);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        category = new Category
                        {
                            CategoryID = (int)reader["CategoryID"],
                            CategoryName = (string)reader["CategoryName"],
                            Description = reader["Description"] as string,
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        };
                    }
                }
            }

            return category;
        }
        public static bool CategoryExistsByName(string categoryName)
        {
            string query = @"SELECT 1 
                     FROM Categories
                     WHERE CategoryName = @CategoryName";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoryName", categoryName);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }
        public static bool CategoryExistsByNameExceptID(string name, int categoryID)
        {
            string query = @"SELECT 1
                     FROM Categories
                     WHERE CategoryName = @CategoryName
                     AND CategoryID <> @CategoryID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoryName", name);
                command.Parameters.AddWithValue("@CategoryID", categoryID);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }
        public static bool UnitCategoryIDExists(int CategoryID)
        {
            string query = "SELECT 1 FROM Categories WHERE CategoryID = @CategoryID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoryID", CategoryID);

                connection.Open();
                object result = command.ExecuteScalar();

                return result != null;
            }
        }

    }
}
