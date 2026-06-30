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
    public class WarehousesDAL
    {
        public static bool Update
(
    Warehouse warehouse,
    SqlConnection connection,
    SqlTransaction transaction
)
        {
            string query = @"
    UPDATE Warehouses
    SET
        WarehouseName = @WarehouseName,
        Location = @Location
    WHERE WarehouseID = @WarehouseID";

            using (SqlCommand command =
                new SqlCommand
                (
                    query,
                    connection,
                    transaction
                ))
            {
                command.Parameters.AddWithValue
                    ("@WarehouseID",
                     warehouse.WarehouseID);

                command.Parameters.AddWithValue
                    ("@WarehouseName",
                     warehouse.WarehouseName);

                command.Parameters.AddWithValue
                    ("@Location",
                     (object)warehouse.Location
                     ?? DBNull.Value);

                int rows =
                    command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static int Insert
(
    Warehouse warehouse,
    SqlConnection connection,
    SqlTransaction transaction
)
        {
            string query = @"
    INSERT INTO Warehouses
    (
        WarehouseName,
        Location,
        IsActive,
        CreatedDate
    )
    VALUES
    (
        @WarehouseName,
        @Location,
        @IsActive,
        @CreatedDate
    );

    SELECT SCOPE_IDENTITY();";

            using (SqlCommand command =
                new SqlCommand
                (
                    query,
                    connection,
                    transaction
                ))
            {
                command.Parameters.AddWithValue
                    ("@WarehouseName",
                     warehouse.WarehouseName);

                command.Parameters.AddWithValue
                    ("@Location",
                     (object)warehouse.Location
                     ?? DBNull.Value);

                command.Parameters.AddWithValue
                    ("@IsActive",
                     warehouse.IsActive);

                command.Parameters.AddWithValue
                    ("@CreatedDate",
                     warehouse.CreatedDate);

                object result =
                    command.ExecuteScalar();

                if (result != null &&
                    int.TryParse
                    (
                        result.ToString(),
                        out int newID
                    ))
                {
                    return newID;
                }

                return -1;
            }
        }
        public static List<InventoryDTO> GetInventory
      (int? warehouseID = null)
        {
            List<InventoryDTO> list =
                new List<InventoryDTO>();

            using (SqlConnection connection =
                new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand("GetInventory", connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    if (warehouseID.HasValue)
                    {
                        command.Parameters.AddWithValue
                            ("@WarehouseID", warehouseID.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue
                            ("@WarehouseID", DBNull.Value);
                    }

                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            InventoryDTO dto =
                                new InventoryDTO();

                            // 🔒 IDs
                            dto.WarehouseID =
                                reader["WarehouseID"] != DBNull.Value
                                ? Convert.ToInt32(reader["WarehouseID"])
                                : 0;

                            dto.ProductID =
                                Convert.ToInt32(reader["ProductID"]);

                            dto.VariantID =
                                Convert.ToInt32(reader["VariantID"]);

                            dto.CategoryID =
                                Convert.ToInt32(reader["CategoryID"]);

                            dto.UnitID =
                                reader["UnitID"] != DBNull.Value
                                ? Convert.ToInt32(reader["UnitID"])
                                : 0;

                            // 👀 Display
                            dto.WarehouseName =
                                reader["WarehouseName"]?.ToString();

                            dto.ProductName =
                                reader["ProductName"]?.ToString();

                            dto.VariantName =
                                reader["VariantName"]?.ToString();

                            dto.CategoryName =
                                reader["CategoryName"]?.ToString();

                            dto.UnitName =
                                reader["UnitName"]?.ToString();

                            dto.Barcode =
                                reader["Barcode"]?.ToString();

                            // 📦 Stock
                            dto.Quantity =
                                Convert.ToDecimal(reader["Quantity"]);

                            // 💰 Prices
                            dto.SalePrice =
                                Convert.ToDecimal(reader["SalePrice"]);

                            dto.PurchasePrice =
                                Convert.ToDecimal(reader["PurchasePrice"]);

                            // 🔥 Active
                            dto.IsActive =
                                Convert.ToBoolean(reader["IsActive"]);

                            list.Add(dto);
                        }
                    }
                }
            }

            return list;
        }
        public static List<Warehouse> GetAllWarehouses()
        {
            List<Warehouse> warehouses = new List<Warehouse>();

            string query = "SELECT * FROM Warehouses";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        warehouses.Add(new Warehouse
                        {
                            WarehouseID = (int)reader["WarehouseID"],
                            WarehouseName = (string)reader["WarehouseName"],
                            Location = reader["Location"] as string,
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"],
                        });
                    }
                }
            }

            return warehouses;
        }
        public static Warehouse GetWarehouseByID(int id)
        {
            Warehouse warehouse = null;

            string query = @"SELECT * FROM Warehouses
                             WHERE WarehouseID = @WarehouseID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@WarehouseID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        warehouse = new Warehouse
                        {
                            WarehouseID = (int)reader["WarehouseID"],
                            WarehouseName = (string)reader["WarehouseName"],
                            Location = reader["Location"] as string,
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"],
                        };
                    }
                }
            }

            return warehouse;
        }
        public static int Insert(Warehouse warehouse)
        {
            string query = @"INSERT INTO Warehouses
                            (WarehouseName, Location, IsActive, CreatedDate)
                            VALUES
                            (@WarehouseName, @Location, @IsActive, @CreatedDate);
                            SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@WarehouseName", warehouse.WarehouseName);
                command.Parameters.AddWithValue("@Location", (object)warehouse.Location ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsActive", warehouse.IsActive);
                command.Parameters.AddWithValue("@CreatedDate", warehouse.CreatedDate);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }

        public static bool Update(Warehouse warehouse)
        {
            string query = @"UPDATE Warehouses
                             SET WarehouseName = @WarehouseName,
                                 Location = @Location

                             WHERE WarehouseID = @WarehouseID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@WarehouseID", warehouse.WarehouseID);
                command.Parameters.AddWithValue("@WarehouseName", warehouse.WarehouseName);
                command.Parameters.AddWithValue("@Location", (object)warehouse.Location ?? DBNull.Value);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        public static bool SetWarehouseActiveStatus(int warehouseID, bool isActive)
        {
            string query = @"UPDATE Warehouses
                             SET IsActive = @IsActive
                             WHERE WarehouseID = @WarehouseID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@WarehouseID", warehouseID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }


    }
}
