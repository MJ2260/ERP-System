using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Entities;


namespace MJERPDataLayer
{
    public class StockMovementsDAL
    {
        public static List<StockMovement> GetMovementsByVariant(int variantID)
        {
            List<StockMovement> movements = new List<StockMovement>();

            string query = @"SELECT * FROM StockMovements
                     WHERE VariantID = @VariantID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VariantID", variantID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        movements.Add(new StockMovement
                        {
                            MovementID = (int)reader["MovementID"],
                            VariantID = (int)reader["VariantID"],
                            WarehouseID = (int)reader["WarehouseID"],
                            MovementTypeID = (int)reader["MovementTypeID"],
                            Quantity = (decimal)reader["Quantity"],
                            ReferenceID = (int)reader["ReferenceID"],
                            Notes = reader["Notes"] as string,
                            CreatedDate = (DateTime)reader["CreatedDate"],
                            CreatedByUserID = (int)reader["CreatedByUserID"],
                            ReferenceTypeID = (int)reader["ReferenceTypeID"]
                        });
                    }
                }
            }

            return movements;
        }
        public static List<StockMovement> GetMovementsByWarehouse(int warehouseID)
        {
            List<StockMovement> movements = new List<StockMovement>();

            string query = @"SELECT * FROM StockMovements
                     WHERE WarehouseID = @WarehouseID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@WarehouseID", warehouseID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        movements.Add(new StockMovement
                        {
                            MovementID = (int)reader["MovementID"],
                            VariantID = (int)reader["VariantID"],
                            WarehouseID = (int)reader["WarehouseID"],
                            MovementTypeID = (int)reader["MovementTypeID"],
                            Quantity = (decimal)reader["Quantity"],
                            ReferenceID = (int)reader["ReferenceID"],
                            Notes = reader["Notes"] as string,
                            CreatedDate = (DateTime)reader["CreatedDate"],
                            CreatedByUserID = (int)reader["CreatedByUserID"],
                            ReferenceTypeID = (int)reader["ReferenceTypeID"]
                        });
                    }
                }
            }

            return movements;
        }
        public static int Insert(StockMovement movement,SqlConnection connection , SqlTransaction transaction)
        {
            string query = @"INSERT INTO StockMovements
(
    VariantID,
    WarehouseID,
    MovementTypeID,
    Quantity,
    ReferenceID,
    Notes,
    CreatedDate,
    CreatedByUserID,
    ReferenceTypeID,
    UnitID
)
VALUES
(
    @VariantID,
    @WarehouseID,
    @MovementTypeID,
    @Quantity,
    @ReferenceID,
    @Notes,
    @CreatedDate,
    @CreatedByUserID,
    @ReferenceTypeID,
    @UnitID
);

SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection,transaction))
            {
                command.Parameters.AddWithValue("@VariantID", movement.VariantID);
                command.Parameters.AddWithValue("@WarehouseID", movement.WarehouseID);
                command.Parameters.AddWithValue("@MovementTypeID", movement.MovementTypeID);
                command.Parameters.AddWithValue("@Quantity", movement.Quantity);
                command.Parameters.AddWithValue("@ReferenceID", (object)movement.ReferenceID ?? DBNull.Value);
                command.Parameters.AddWithValue("@Notes", (object)movement.Notes ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedDate", movement.CreatedDate);
                command.Parameters.AddWithValue("@CreatedByUserID", movement.CreatedByUserID);
                command.Parameters.AddWithValue("@UnitID",(object)movement.UnitID ?? DBNull.Value);
                command.Parameters.AddWithValue("@ReferenceTypeID", (object)movement.ReferenceTypeID ?? DBNull.Value);

                

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }

        public static List<MovementViewDto> GetMovementsViewByWarehouse(int warehouseID)
        {
            List<MovementViewDto> movements = new List<MovementViewDto>();

            string procedureName = "SP_GetStockMovementsByWarehouse";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@WarehouseID", warehouseID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        movements.Add(new MovementViewDto
                        {
                            // فحص وحماية كل الحقول من الـ DBNull
                            ID = reader["MovementID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["MovementID"]),

                            Product = reader["ProductName"] == DBNull.Value ? "" : reader["ProductName"].ToString(),
                            Warehouse = reader["WarehouseName"] == DBNull.Value ? "" : reader["WarehouseName"].ToString(),
                            Type = reader["MovementType"] == DBNull.Value ? "" : reader["MovementType"].ToString(),

                            // حماية حقل الكمية ديسيمل
                            Quantity = reader["Quantity"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Quantity"]),

                            ReferenceType = reader["ReferenceType"] == DBNull.Value ? "" : reader["ReferenceType"].ToString(),

                            // حماية الـ ReferenceID (هو الأقوى احتمالاً يكون NULL بالفواتير القديمة أو الجرد)
                            ReferenceID = reader["ReferenceID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ReferenceID"]),

                            User = reader["UserName"] == DBNull.Value ? "" : reader["UserName"].ToString(),

                            AffectDirection = reader["AffectDirection"] == DBNull.Value ? 0 : Convert.ToInt32(reader["AffectDirection"]),

                            Date = reader["CreatedDate"] == DBNull.Value ? DateTime.Now : (DateTime)reader["CreatedDate"],

                            Notes = reader["Notes"] == DBNull.Value ? "" : reader["Notes"].ToString()
                        });
                    }
                }
            }

            return movements;
        }
        public static StockMovement GetMovement(int MovementID)
        {

            StockMovement Movement = null;
            string query = @"select * from StockMovements where MovementID =@MovementID ";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@MovementID", MovementID);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Movement = new StockMovement();

                        Movement.MovementID = (int)reader["MovementID"];
                        Movement.VariantID = (int)reader["VariantID"];
                        Movement.WarehouseID = (int)reader["WarehouseID"];
                        Movement.MovementTypeID = (int)reader["MovementTypeID"];
                        Movement.Quantity = (decimal)reader["Quantity"];
                        Movement.ReferenceID = (int)reader["ReferenceID"];
                        Movement.Notes = (string)reader["Notes"];
                        Movement.CreatedByUserID = (int)reader["CreatedByUserID"];
                        Movement.ReferenceTypeID = (int)reader["ReferenceTypeID"];

                        
                    }
                }
            }

            return Movement;
        }


    }
    
}
