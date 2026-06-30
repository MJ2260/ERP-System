using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Entities;

namespace MJERPDataLayer
{
    public class RolesDAL
    {
        public static List<Role> GetAllRoles()
        {
            List<Role> roles = new List<Role>();

            string query = "select * from Roles";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString)) {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roles.Add(new Role
                            {
                                RoleID = (int)reader["RoleID"],
                                RoleName = (string)reader["RoleName"],
                                Description = (string)reader["Description"],
                                IsActive = (bool)reader["IsActive"],
                                CreatedDate = (DateTime)reader["CreatedDate"]
                            });
                        }
                    }
                }
            }
            return roles;



        }

        public static Role GetRoleByID(int id)
        {
            Role role = null;
            string query = @"select * from Roles
                            where RoleID=@RoleID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
                using(SqlCommand command = new SqlCommand(query,connection))
            {
                command.Parameters.AddWithValue("@RoleID", id);
                connection.Open();
                using(SqlDataReader reader = command.ExecuteReader())
                {
                    if(reader.Read())
                    {
                        role.RoleID = (int)reader["RoleID"];
                        role.RoleName = (string)reader["RoleName"];
                        role.Description = (string)reader["Description"];
                        role.IsActive = (bool)reader["IsActive"];
                        role.CreatedDate = (DateTime)reader["CreatedDate"];
                    }
                }
            }
            return role;

        }

    }
}
