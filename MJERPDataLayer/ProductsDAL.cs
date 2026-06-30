using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Entities;
using Shared.DTOs;

namespace MJERPDataLayer
{
    public class ProductsDAL
    {
        public static List<ProductDTO> GetProducts(int? warehouseId)
        {
            List<ProductDTO> list = new List<ProductDTO>();

            using (SqlConnection conn =
                   new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand cmd =
                       new SqlCommand("GetProducts", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@WarehouseID",
                        warehouseId ?? (object)DBNull.Value);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProductDTO item = new ProductDTO
                            {
                                ProductID = Convert.ToInt32(reader["ProductID"]),
                                VariantID = Convert.ToInt32(reader["VariantID"]),
                                CategoryID = Convert.ToInt32(reader["CategoryID"]),

                                UnitID = reader["UnitID"] != DBNull.Value
                                    ? Convert.ToInt32(reader["UnitID"])
                                    : 0,

                                Barcode = reader["Barcode"]?.ToString() ?? "",

                                ProductName = reader["ProductName"]?.ToString() ?? "",
                                VariantName = reader["VariantName"]?.ToString() ?? "",
                                CategoryName = reader["CategoryName"]?.ToString() ?? "",
                                UnitName = reader["UnitName"]?.ToString() ?? "",

                                Quantity = reader["Quantity"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["Quantity"])
                                    : 0,

                                SalePrice = reader["SalePrice"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["SalePrice"])
                                    : 0,

                                PurchasePrice = reader["PurchasePrice"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["PurchasePrice"])
                                    : 0,

                                SoldQuantity = reader["SoldQuantity"] != DBNull.Value
                                    ? Convert.ToDecimal(reader["SoldQuantity"])
                                    : 0,

                                Status = reader["Status"]?.ToString() ?? ""
                            };

                            list.Add(item);
                        }
                    }
                }
            }

            return list;
        }
        private static Product MapProduct(SqlDataReader reader)
        {
            return new Product
            {
                ProductID = (int)reader["ProductID"],
                ProductName = (string)reader["ProductName"],
                CategoryID = (int)reader["CategoryID"],
                BaseUnitID = (int)reader["BaseUnitID"],
                IsActive = (bool)reader["IsActive"],
                CreatedDate = (DateTime)reader["CreatedDate"],
                CreatedByUserID = (int)reader["CreatedByUserID"]
            };
        }

        public static List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            string query = "SELECT * FROM Products";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(MapProduct(reader));
                    }
                }
            }

            return products;
        }

        public static List<Product> GetAllProductsByCategoryID(int CategoryID)
        {
            List<Product> products = new List<Product>();

            string query = @"select * from Products
                            where CategoryID =@CategoryID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@CategoryID", CategoryID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(MapProduct(reader));
                    }
                }
            }

            return products;
        }

        public static Product GetProductByID(int id)
        {
            Product product = null;

            string query = @"SELECT * FROM Products
                     WHERE ProductID = @ProductID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProductID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        product = MapProduct(reader);
                    }
                }
            }

            return product;
        }
        public static int Insert(Product product, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"INSERT INTO Products
            (ProductName, CategoryID, BaseUnitID, IsActive, CreatedDate, CreatedByUserID)
            VALUES
            (@ProductName, @CategoryID, @BaseUnitID, @IsActive, @CreatedDate, @CreatedByUserID);
            SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@ProductName", product.ProductName);
                command.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                command.Parameters.AddWithValue("@BaseUnitID", product.BaseUnitID);
                command.Parameters.AddWithValue("@IsActive", product.IsActive);
                command.Parameters.AddWithValue("@CreatedDate", product.CreatedDate);
                command.Parameters.AddWithValue("@CreatedByUserID", product.CreatedByUserID);

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int id))
                    return id;

                return -1;
            }
        }
        public static bool Update(Product product, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"UPDATE Products
             SET ProductName = @ProductName,
                 CategoryID = @CategoryID,
                 BaseUnitID = @BaseUnitID
             WHERE ProductID = @ProductID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@ProductID", product.ProductID);
                command.Parameters.AddWithValue("@ProductName", product.ProductName);
                command.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                command.Parameters.AddWithValue("@BaseUnitID", product.BaseUnitID);

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static bool SetProductActiveStatus(int productID, bool isActive)
        {
            string query = @"UPDATE Products
                     SET IsActive = @IsActive
                     WHERE ProductID = @ProductID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProductID", productID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static bool ProductIDExists(int ProductID)
        {
            string query = "SELECT 1 FROM Products WHERE ProductID = @ProductID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProductID", ProductID);

                connection.Open();
                object result = command.ExecuteScalar();

                return result != null;
            }
        }

    }
}
