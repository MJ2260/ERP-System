using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class AuditLogDAL
    {

        // ✅ Insert داخل Transaction (هذا الأساسي)
        public void Insert(AuditLog log, SqlConnection conn, SqlTransaction transaction)
        {
            string query = @"INSERT INTO AuditLogs
        (TableName, RecordID, ActionType, OldValue, NewValue, ActionDate, PerformedByUserID)
        VALUES
        (@TableName, @RecordID, @ActionType, @OldValue, @NewValue, @ActionDate, @UserId)";

            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
            {
                cmd.Parameters.Add("@TableName", SqlDbType.NVarChar).Value = log.TableName;
                cmd.Parameters.Add("@RecordID", SqlDbType.Int).Value = log.RecordID;
                cmd.Parameters.Add("@ActionType", SqlDbType.NVarChar).Value = log.ActionType;
                cmd.Parameters.Add("@OldValue", SqlDbType.NVarChar).Value = (object)log.OldValue ?? DBNull.Value;
                cmd.Parameters.Add("@NewValue", SqlDbType.NVarChar).Value = (object)log.NewValue ?? DBNull.Value;
                cmd.Parameters.Add("@ActionDate", SqlDbType.DateTime).Value = log.ActionDate;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = log.PerformedByUserID;

                cmd.ExecuteNonQuery();
            }
        }

        // 🔹 (اختياري) بدون Transaction
        public void Insert(AuditLog log, string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"INSERT INTO AuditLogs
            (TableName, RecordID, ActionType, OldValue, NewValue, ActionDate, PerformedByUserID)
            VALUES
            (@TableName, @RecordID, @ActionType, @OldValue, @NewValue, @ActionDate, @UserId)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@TableName", SqlDbType.NVarChar).Value = log.TableName;
                    cmd.Parameters.Add("@RecordID", SqlDbType.Int).Value = log.RecordID;
                    cmd.Parameters.Add("@ActionType", SqlDbType.NVarChar).Value = log.ActionType;
                    cmd.Parameters.Add("@OldValue", SqlDbType.NVarChar).Value = (object)log.OldValue ?? DBNull.Value;
                    cmd.Parameters.Add("@NewValue", SqlDbType.NVarChar).Value = (object)log.NewValue ?? DBNull.Value;
                    cmd.Parameters.Add("@ActionDate", SqlDbType.DateTime).Value = log.ActionDate;
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = log.PerformedByUserID;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 🔹 (اختياري) للعرض بالتقارير
        public List<AuditLog> GetAll(string connectionString)
        {
            List<AuditLog> list = new List<AuditLog>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM AuditLogs ORDER BY ActionDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new AuditLog
                            {
                                AuditLogID = (int)reader["AuditLogID"],
                                TableName = reader["TableName"].ToString(),
                                RecordID = (int)reader["RecordID"],
                                ActionType = reader["ActionType"].ToString(),
                                OldValue = reader["OldValue"]?.ToString(),
                                NewValue = reader["NewValue"]?.ToString(),
                                ActionDate = (DateTime)reader["ActionDate"],
                                PerformedByUserID = (int)reader["PerformedByUserID"]
                            });
                        }
                    }
                }
            }

            return list;
        }

    }
}
