using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;

namespace MJERPDataLayer
{
    public class PaymentTypesDAL
    {
            public static List<PaymentType> GetAll()
            {
                List<PaymentType> list = new List<PaymentType>();

                string query = "SELECT * FROM PaymentTypes";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PaymentType
                            {
                                PaymentTypeID = (int)reader["PaymentTypeID"],
                                Name = (string)reader["Name"],
                                IsImmediatePayment = (bool)reader["IsImmediatePayment"]
                            });
                        }
                    }
                }

                return list;
            }

            public static PaymentType GetPaymentTypeByID(int id)
            {
                PaymentType type = null;

                string query = @"SELECT * FROM PaymentTypes
                             WHERE PaymentTypeID = @PaymentTypeID";

                using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PaymentTypeID", id);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            type = new PaymentType
                            {
                                PaymentTypeID = (int)reader["PaymentTypeID"],
                                Name = (string)reader["Name"],
                                IsImmediatePayment = (bool)reader["IsImmediatePayment"]
                            };
                        }
                    }
                }

                return type;
            }

        public static bool PaymentTypeExistsByName(string name)
        {
            string query = @"SELECT 1
                     FROM PaymentTypes
                     WHERE Name = @Name";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Name", name);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }
        public static int Insert(PaymentType type)
        {
            string query = @"INSERT INTO PaymentTypes (Name, IsImmediatePayment)
                     VALUES (@Name, @IsImmediatePayment);
                     SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Name", type.Name);
                command.Parameters.AddWithValue("@IsImmediatePayment", type.IsImmediatePayment);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }
    }
    }
