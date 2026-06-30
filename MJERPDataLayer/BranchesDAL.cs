using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace MJERPDataLayer
{
    public class BranchesDAL
    {
        public static List<Branch> GetAllBranches()
        {
            List<Branch> branches = new List<Branch>();

            string query = "SELECT * FROM Branches";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        branches.Add(new Branch
                        {
                            BranchID = (int)reader["BranchID"],
                            Name = (string)reader["Name"],
                            Location = reader["Location"] as string,
                            IsActive = (bool)reader["IsActive"],
                            CreatedAt = (DateTime)reader["CreatedAt"]
                        });
                    }
                }
            }

            return branches;
        }

        public static Branch GetBranchByID(int id)
        {
            Branch branch = null;

            string query = @"SELECT * FROM Branches
                             WHERE BranchID = @BranchID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@BranchID", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        branch = new Branch
                        {
                            BranchID = (int)reader["BranchID"],
                            Name = (string)reader["Name"],
                            Location = reader["Location"] as string,
                            IsActive = (bool)reader["IsActive"],
                            CreatedAt = (DateTime)reader["CreatedAt"]
                        };
                    }
                }
            }

            return branch;
        }

        public static int Insert(Branch branch)
        {
            string query = @"INSERT INTO Branches
                            (Name, Location, IsActive, CreatedAt)
                            VALUES
                            (@Name, @Location, @IsActive, @CreatedAt);
                            SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Name", branch.Name);
                command.Parameters.AddWithValue("@Location", (object)branch.Location ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsActive", branch.IsActive);
                command.Parameters.AddWithValue("@CreatedAt", branch.CreatedAt);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int newID))
                    return newID;

                return -1;
            }
        }

        public static bool Update(Branch branch)
        {
            string query = @"UPDATE Branches
                             SET Name = @Name,
                                 Location = @Location
                             WHERE BranchID = @BranchID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@BranchID", branch.BranchID);
                command.Parameters.AddWithValue("@Name", branch.Name);
                command.Parameters.AddWithValue("@Location", (object)branch.Location ?? DBNull.Value);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        public static bool SetBranchActiveStatus(int branchID, bool isActive)
        {
            string query = @"UPDATE Branches
                             SET IsActive = @IsActive
                             WHERE BranchID = @BranchID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@BranchID", branchID);
                command.Parameters.AddWithValue("@IsActive", isActive);

                connection.Open();

                int rows = command.ExecuteNonQuery();

                return rows > 0;
            }
        }
    
}
}
