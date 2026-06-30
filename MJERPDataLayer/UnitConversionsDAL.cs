using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class UnitConversionsDAL
    {
        public static List<UnitConversion> GetConversionsByProductID(int productID)
        {
            List<UnitConversion> conversions = new List<UnitConversion>();

            string query = @"SELECT * 
                     FROM UnitConversions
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
                        conversions.Add(new UnitConversion
                        {
                            ConversionID = (int)reader["ConversionID"],
                            ProductID = (int)reader["ProductID"],
                            UnitID = (int)reader["UnitID"],
                            ConversionFactor = (decimal)reader["ConversionFactor"],
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"],
                            CreatedByUserID = (int)reader["CreatedByUserID"]
                        });
                    }
                }
            }

            return conversions;
        }
        public static decimal GetConversionFactor(int productID, int unitID)
        {
            decimal factor = 0;

            string query = @"SELECT ConversionFactor
                     FROM UnitConversions
                     WHERE ProductID = @ProductID
                     AND UnitID = @UnitID
                     AND IsActive = 1";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProductID", productID);
                command.Parameters.AddWithValue("@UnitID", unitID);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                    factor = Convert.ToDecimal(result);
            }

            return factor;
        }
        public static bool ConversionExists(int productID, int unitID)
        {
            string query = @"SELECT 1
                     FROM UnitConversions
                     WHERE ProductID = @ProductID
                     AND UnitID = @UnitID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProductID", productID);
                command.Parameters.AddWithValue("@UnitID", unitID);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }
        public static int Insert(UnitConversion conversion)
        {
            string query = @"INSERT INTO UnitConversions
                    (ProductID, UnitID, ConversionFactor, IsActive, CreatedDate, CreatedByUserID)
                    VALUES
                    (@ProductID, @UnitID, @ConversionFactor, @IsActive, @CreatedDate, @CreatedByUserID);
                    SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProductID", conversion.ProductID);
                command.Parameters.AddWithValue("@UnitID", conversion.UnitID);
                command.Parameters.AddWithValue("@ConversionFactor", conversion.ConversionFactor);
                command.Parameters.AddWithValue("@IsActive", conversion.IsActive);
                command.Parameters.AddWithValue("@CreatedDate", conversion.CreatedDate);
                command.Parameters.AddWithValue("@CreatedByUserID", conversion.CreatedByUserID);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int id))
                    return id;

                return -1;
            }
        }
        public static bool Update(UnitConversion conversion)
        {
            string query = @"UPDATE UnitConversions
                     SET UnitID = @UnitID,
                         ConversionFactor = @ConversionFactor
                     WHERE ConversionID = @ConversionID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ConversionID", conversion.ConversionID);
                command.Parameters.AddWithValue("@UnitID", conversion.UnitID);
                command.Parameters.AddWithValue("@ConversionFactor", conversion.ConversionFactor);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static bool SetConversionActiveStatus(int conversionID, bool isActive)
        {
            string query = @"UPDATE UnitConversions
                     SET IsActive = @IsActive
                     WHERE ConversionID = @ConversionID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ConversionID", conversionID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
    }
}
