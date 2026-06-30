using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class UnitsDAL
    {

        public static List<Unit> GetAllUnits()
        {
            List<Unit> units = new List<Unit>();

            string query = "SELECT * FROM Units";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        units.Add(new Unit
                        {
                            UnitID = (int)reader["UnitID"],
                            UnitName = (string)reader["UnitName"],
                            UnitSymbol = (string)reader["UnitSymbol"],
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        });
                    }
                }
            }

            return units;
        }
        public static Unit GetUnitByID(int id)
        {
            Unit unit = null;

            string query = @"SELECT * FROM Units
                     WHERE UnitID = @UnitID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UnitID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        unit = new Unit
                        {
                            UnitID = (int)reader["UnitID"],
                            UnitName = (string)reader["UnitName"],
                            UnitSymbol = (string)reader["UnitSymbol"],
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"]
                        };
                    }
                }
            }

            return unit;
        }
        public static int Insert(Unit unit)
        {
            string query = @"INSERT INTO Units
                    (UnitName, UnitSymbol, IsActive, CreatedDate)
                    VALUES
                    (@UnitName, @UnitSymbol, @IsActive, @CreatedDate);
                    SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UnitName", unit.UnitName);
                command.Parameters.AddWithValue("@UnitSymbol", unit.UnitSymbol);
                command.Parameters.AddWithValue("@IsActive", unit.IsActive);
                command.Parameters.AddWithValue("@CreatedDate", unit.CreatedDate);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int id))
                    return id;

                return -1;
            }
        }
        public static bool UnitExistsByName(string unitName)
        {
            string query = @"SELECT 1
                     FROM Units
                     WHERE UnitName = @UnitName";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UnitName", unitName);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }

        public static bool UnitSymbolExistsByName(string UnitSymbol)
        {
            string query = @"SELECT 1
                     FROM Units
                     WHERE UnitSymbol = @UnitSymbol";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UnitSymbol", UnitSymbol);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }
        public static bool Update(Unit unit)
        {
            string query = @"UPDATE Units
                     SET UnitName = @UnitName,
                         UnitSymbol = @UnitSymbol
                     WHERE UnitID = @UnitID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UnitID", unit.UnitID);
                command.Parameters.AddWithValue("@UnitName", unit.UnitName);
                command.Parameters.AddWithValue("@UnitSymbol", unit.UnitSymbol);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static bool SetUnitActiveStatus(int unitID, bool isActive)
        {
            string query = @"UPDATE Units
                     SET IsActive = @IsActive
                     WHERE UnitID = @UnitID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UnitID", unitID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static bool UnitExistsByNameExceptID(Unit unit)
        {
            string query = @"SELECT 1
                     FROM Units
                     WHERE UnitName = @UnitName
                     AND UnitID <> @UnitID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UnitName", unit.UnitName);
                command.Parameters.AddWithValue("@UnitID", unit.UnitID);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }
        public static bool UnitIDExists(int UnitID)
        {
            string query = "SELECT 1 FROM Units WHERE UnitID = @UnitID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UnitID", UnitID);

                connection.Open();
                object result = command.ExecuteScalar();

                return result != null;
            }
        }


    }
}
