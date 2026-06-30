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
    public class BranchWarehouseDAL
    {
        public static List<Branch>
    GetBranchesByWarehouseID(int warehouseID)
        {
            List<Branch> branches =
                new List<Branch>();

            string query = @"
    SELECT b.*
    FROM BranchWarehouse bw

    INNER JOIN Branches b
        ON b.BranchID = bw.BranchID

    WHERE bw.WarehouseID = @WarehouseID";

            using (SqlConnection connection =
                new SqlConnection(clsDataSettings.ConnectionString))

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue
                    ("@WarehouseID", warehouseID);

                connection.Open();

                using (SqlDataReader reader =
                    command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        branches.Add(new Branch
                        {
                            BranchID =
                                (int)reader["BranchID"],

                            Name =
                                (string)reader["Name"],

                            Location =
                                reader["Location"] as string,

                            IsActive =
                                (bool)reader["IsActive"],

                            CreatedAt =
                                (DateTime)reader["CreatedAt"]
                        });
                    }
                }
            }

            return branches;
        }
        public static List<WarehouseDTO> GetWarehousesByUserID(int userID)
        {
            List<WarehouseDTO> warehouses = new List<WarehouseDTO>();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand("GetUserWarehouses", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@UserID", userID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        warehouses.Add(new WarehouseDTO
                        {
                            WarehouseID = (int)reader["WarehouseID"],
                            WarehouseName = (string)reader["WarehouseName"],
                           
                        });
                    }
                }
            }

            return warehouses;
        }
        // 🔹 جلب كل المخازن الخاصة بفرع معين
        public static List<Warehouse> GetWarehousesByBranchID(int branchID)
        {
            List<Warehouse> warehouses = new List<Warehouse>();

            string query = @"SELECT w.*
                             FROM BranchWarehouse bw
                             INNER JOIN Warehouses w 
                             ON bw.WarehouseID = w.WarehouseID
                             WHERE bw.BranchID = @BranchID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@BranchID", branchID);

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

        // 🔹 ربط مخزن بفرع
        public static bool Insert(int branchID, int warehouseID)
        {
            string query = @"INSERT INTO BranchWarehouse (BranchID, WarehouseID)
                             VALUES (@BranchID, @WarehouseID)";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@BranchID", branchID);
                command.Parameters.AddWithValue("@WarehouseID", warehouseID);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        // 🔹 حذف ربط
        public static bool Delete(int branchID, int warehouseID)
        {
            string query = @"DELETE FROM BranchWarehouse
                             WHERE BranchID = @BranchID 
                             AND WarehouseID = @WarehouseID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@BranchID", branchID);
                command.Parameters.AddWithValue("@WarehouseID", warehouseID);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }


        public static bool DeleteByWarehouseID
(
    int warehouseID,
    SqlConnection connection,
    SqlTransaction transaction
)
        {
            string query = @"
    DELETE FROM BranchWarehouse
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
                     warehouseID);

                command.ExecuteNonQuery();

                return true;
            }
        }
        public static bool Insert
(
    int branchID,
    int warehouseID,
    SqlConnection connection,
    SqlTransaction transaction
)
        {
            string query = @"
    INSERT INTO BranchWarehouse
    (
        BranchID,
        WarehouseID
    )
    VALUES
    (
        @BranchID,
        @WarehouseID
    )";

            using (SqlCommand command =
                new SqlCommand
                (
                    query,
                    connection,
                    transaction
                ))
            {
                command.Parameters.AddWithValue
                    ("@BranchID", branchID);

                command.Parameters.AddWithValue
                    ("@WarehouseID", warehouseID);

                int rows =
                    command.ExecuteNonQuery();

                return rows > 0;
            }
        }
        // 🔹 حذف كل مخازن فرع (للتحديث)
        public static bool DeleteByBranchID(int branchID)
        {
            string query = @"DELETE FROM BranchWarehouse
                             WHERE BranchID = @BranchID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@BranchID", branchID);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
    }
}