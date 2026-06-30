using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class stockTransfersDAL
    {
        public static List<StockTransfer> GetAllTransfers()
        {
            List<StockTransfer> transfers = new List<StockTransfer>();

            string query = "SELECT * FROM StockTransfers";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        transfers.Add(new StockTransfer
                        {
                            TransferID = (int)reader["TransferID"],
                            FromWarehouseID = (int)reader["FromWarehouseID"],
                            ToWarehouseID = (int)reader["ToWarehouseID"],
                            TransferDate = (DateTime)reader["TransferDate"],
                            Notes = reader["Notes"] as string,
                            CreatedByUserID = (int)reader["CreatedByUserID"]
                        });
                    }
                }
            }

            return transfers;
        }
        public static StockTransfer GetTransferByID(int transferID)
        {
            StockTransfer transfer = null;

            string query = @"SELECT * FROM StockTransfers
                     WHERE TransferID = @TransferID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TransferID", transferID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        transfer = new StockTransfer
                        {
                            TransferID = (int)reader["TransferID"],
                            FromWarehouseID = (int)reader["FromWarehouseID"],
                            ToWarehouseID = (int)reader["ToWarehouseID"],
                            TransferDate = (DateTime)reader["TransferDate"],
                            Notes = reader["Notes"] as string,
                            CreatedByUserID = (int)reader["CreatedByUserID"]
                        };
                    }
                }
            }

            return transfer;
        }
      

        public static int Insert(
     StockTransfer transfer,
     SqlConnection connection,
     SqlTransaction transaction)
        {
            string query = @"INSERT INTO StockTransfers
                    (FromWarehouseID, ToWarehouseID, TransferDate, Notes, CreatedByUserID)
                    VALUES
                    (@FromWarehouseID, @ToWarehouseID, @TransferDate, @Notes, @CreatedByUserID);
                    SELECT SCOPE_IDENTITY();";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@FromWarehouseID", transfer.FromWarehouseID);
                command.Parameters.AddWithValue("@ToWarehouseID", transfer.ToWarehouseID);
                command.Parameters.AddWithValue("@TransferDate", transfer.TransferDate);
                command.Parameters.AddWithValue("@Notes", (object)transfer.Notes ?? DBNull.Value);
                command.Parameters.AddWithValue("@CreatedByUserID", transfer.CreatedByUserID);

                object result = command.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }

    }
}
