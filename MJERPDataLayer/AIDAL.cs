using System;
using System.Data;
using System.Data.SqlClient;

namespace MJERPDataLayer
{
    public class AIDAL
    {
        public static DataTable SearchInventory(string keyword, int? categoryID = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_AI_SearchInventory", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Keyword", string.IsNullOrWhiteSpace(keyword) ? (object)DBNull.Value : keyword.Trim());
                command.Parameters.AddWithValue("@CategoryID", categoryID.HasValue ? (object)categoryID.Value : DBNull.Value);

                connection.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public static DataSet GetBusinessPulse()
        {
            DataSet ds = new DataSet();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_AI_GetBusinessPulse", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(ds);
                }
            }

            return ds;
        }

        public static DataSet GetInventoryAlerts()
        {
            DataSet ds = new DataSet();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("sp_AI_GetInventoryAlerts", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(ds);
                }
            }

            return ds;
        }
    }
}