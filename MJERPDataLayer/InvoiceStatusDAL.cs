using System;
using System.Collections.Generic;
using System.Data.SqlClient;

using Entities;

namespace MJERPDataLayer
{
    public class InvoiceStatusDAL
    {  public static List<InvoiceStatus> GetAll()
            {
                List<InvoiceStatus> list = new List<InvoiceStatus>();

                string query = "SELECT * FROM InvoiceStatus";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new InvoiceStatus
                            {
                                StatusID = (int)reader["StatusID"],
                                Name = (string)reader["Name"]
                            });
                        }
                    }
                }

                return list;
            }

            public static InvoiceStatus GetByID(int id)
            {
                InvoiceStatus status = null;

                string query = @"SELECT * FROM InvoiceStatus
                             WHERE StatusID = @StatusID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StatusID", id);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            status = new InvoiceStatus
                            {
                                StatusID = (int)reader["StatusID"],
                                Name = (string)reader["Name"]
                            };
                        }
                    }
                }

                return status;
            }

            public static int Insert(InvoiceStatus status)
            {
                string query = @"INSERT INTO InvoiceStatus (Name)
                             VALUES (@Name);
                             SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", status.Name);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int newID))
                        return newID;

                    return -1;
                }
            }
        }
    }


