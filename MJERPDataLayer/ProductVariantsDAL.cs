using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Entities;
using Shared.DTOs;

namespace MJERPDataLayer
{
    public class ProductVariantsDAL
    {
        // ================= MAP =================
        private static ProductVariant MapVariant(SqlDataReader reader)
        {
            return new ProductVariant
            {
                VariantID = (int)reader["VariantID"],
                ProductID = (int)reader["ProductID"],
                VariantName = (string)reader["VariantName"],
                SKU = reader["SKU"] as string,
                IsActive = (bool)reader["IsActive"],
                CreatedDate = (DateTime)reader["CreatedDate"],
                CreatedByUserID = (int)reader["CreatedByUserID"]
            };
        }

        // ================= GET BY PRODUCT =================


        public static List<ProductVariant> GetVariantsByProductIdAndUnitID(int productID, int unitID)
        {
            List<ProductVariant> variants = new List<ProductVariant>();

            string query = @"SELECT 
    pv.VariantID,
    pv.ProductID,
    pv.VariantName,
    pv.SKU,
    pv.IsActive,
    pv.CreatedDate,
    pv.CreatedByUserID,

    ISNULL(vup.SalePrice, 0) AS SalePrice,
    ISNULL(vup.PurchasePrice, 0) AS PurchasePrice

FROM ProductVariants pv

OUTER APPLY
(
    SELECT TOP 1 *
    FROM VariantUnitPrices v
    WHERE v.VariantID = pv.VariantID
    AND v.UnitID = @UnitID
    ORDER BY v.IsDefault DESC, v.CreatedDate DESC
) vup

WHERE pv.ProductID = @ProductID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProductID", productID);
                command.Parameters.AddWithValue("@UnitID", unitID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        variants.Add(MapVariant(reader));
                    }
                }
            }

            return variants;
        }
        public static List<VariantGridDto> GetVariants(string search)
        {
            List<VariantGridDto> list = new List<VariantGridDto>();

            using (SqlConnection con = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SearchVariants", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = search;

                    con.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new VariantGridDto
                            {
                                VariantID = (int)reader["VariantID"],
                                UnitID = reader["UnitID"] == DBNull.Value ? 0 : (int)reader["UnitID"],

                                ProductVName = reader["VariantName"].ToString(),
                                Price = Convert.ToDecimal(reader["SalePrice"]),
                                Barcode = reader["Barcode"].ToString()
                            });
                        }
                    }
                }
            }

            return list;
        }
        public static List<ProductVariant> GetVariantsByProductID(int productID)
        {
            List<ProductVariant> variants = new List<ProductVariant>();

            string query = @"SELECT * FROM ProductVariants
                             WHERE ProductID = @ProductID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProductID", productID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        variants.Add(MapVariant(reader));
                    }
                }
            }

            return variants;
        }

        // ================= GET BY ID =================
        public static ProductVariant GetVariantByID(int id)
        {
            ProductVariant variant = null;

            string query = @"SELECT * FROM ProductVariants
                             WHERE VariantID = @VariantID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        variant = MapVariant(reader);
                }
            }

            return variant;
        }

        public static ProductVariant
GetVariantByID(
    int id,
    SqlConnection connection,
    SqlTransaction transaction)
        {
            ProductVariant variant =
                null;

            string query =
            @"SELECT *
      FROM ProductVariants
      WHERE VariantID =
      @VariantID";

            using (
                SqlCommand command =
                new SqlCommand(
                    query,
                    connection,
                    transaction))
            {
                command.Parameters
                .AddWithValue(
                    "@VariantID",
                    id);

                using (
                    SqlDataReader reader =
                    command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        variant =
                            MapVariant(
                                reader);
                    }
                }
            }

            return variant;
        }
        public static ProductVariant GetVariantByIDin(int id)
        {
            ProductVariant variant = null;

            string query = @"
SELECT ProductVariants.*, Units.UnitID
FROM     ProductVariants INNER JOIN
                  VariantBarcodes ON ProductVariants.VariantID = VariantBarcodes.VariantID INNER JOIN
                  Units ON VariantBarcodes.UnitID = Units.UnitID
				  WHERE ProductVariants.VariantID =  @VariantID";



            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        variant = new ProductVariant
                        {
                            VariantID = (int)reader["VariantID"],
                            ProductID = (int)reader["ProductID"],
                            VariantName = (string)reader["VariantName"],
                            SKU = reader["SKU"] as string,
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"],
                            CreatedByUserID = (int)reader["CreatedByUserID"],
                            UnitID = (int)reader["UnitID"]
                        };
                    }
                }

                return variant;
            }
        }

        // ================= INSERT (Transaction) =================
        public static int Insert(ProductVariant variant, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"INSERT INTO ProductVariants
            (ProductID, VariantName, SKU, IsActive, CreatedDate, CreatedByUserID)
            VALUES
            (@ProductID, @VariantName, @SKU, @IsActive, @CreatedDate, @CreatedByUserID);
            SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@ProductID", variant.ProductID);
                command.Parameters.AddWithValue("@VariantName", variant.VariantName);
                command.Parameters.AddWithValue("@SKU", (object)variant.SKU ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsActive", variant.IsActive);
                command.Parameters.AddWithValue("@CreatedDate", variant.CreatedDate);
                command.Parameters.AddWithValue("@CreatedByUserID", variant.CreatedByUserID);

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int id))
                    return id;

                return -1;
            }
        }

        // ================= UPDATE (Transaction) =================
        public static bool Update(ProductVariant variant, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"UPDATE ProductVariants
                             SET VariantName = @VariantName,
                                 SKU = @SKU
                             WHERE VariantID = @VariantID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@VariantID", variant.VariantID);
                command.Parameters.AddWithValue("@VariantName", variant.VariantName);
                command.Parameters.AddWithValue("@SKU", (object)variant.SKU ?? DBNull.Value);

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        // ================= ACTIVATE / DEACTIVATE =================
        public static bool SetVariantActiveStatus(int variantID, bool isActive)
        {
            string query = @"UPDATE ProductVariants
                             SET IsActive = @IsActive
                             WHERE VariantID = @VariantID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantID", variantID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        // ================= VALIDATIONS =================

        public static bool VariantNameExistsByProduct(string variantName, int productID)
        {
            string query = @"SELECT 1 FROM ProductVariants
                             WHERE VariantName = @VariantName
                             AND ProductID = @ProductID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantName", variantName);
                command.Parameters.AddWithValue("@ProductID", productID);

                connection.Open();

                return command.ExecuteScalar() != null;
            }
        }

        public static bool VariantNameExistsByProductExceptID(string variantName, int productID, int variantID)
        {
            string query = @"SELECT 1 FROM ProductVariants
                             WHERE VariantName = @VariantName
                             AND ProductID = @ProductID
                             AND VariantID <> @VariantID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantName", variantName);
                command.Parameters.AddWithValue("@ProductID", productID);
                command.Parameters.AddWithValue("@VariantID", variantID);

                connection.Open();

                return command.ExecuteScalar() != null;
            }
        }

        public static bool SKUExists(string sku)
        {
            string query = @"SELECT 1 FROM ProductVariants
                             WHERE SKU = @SKU";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@SKU", sku);

                connection.Open();

                return command.ExecuteScalar() != null;
            }
        }

        public static bool SKUExistsExceptID(string sku, int variantID)
        {
            string query = @"SELECT 1 FROM ProductVariants
                             WHERE SKU = @SKU
                             AND VariantID <> @VariantID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@SKU", sku);
                command.Parameters.AddWithValue("@VariantID", variantID);

                connection.Open();

                return command.ExecuteScalar() != null;
            }
        }
    }
}