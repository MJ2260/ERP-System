using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;

namespace MJERPDataLayer
{
    public class UsersDAL
    {

        public static int Insert(User user)
        {
            string query = @"INSERT INTO Users
(FullName, Username, PasswordHash, RoleID, IsActive, CreatedDate, BranchID, CashBoxID)
VALUES
(@FullName, @Username, @PasswordHash, @RoleID, @IsActive, @CreatedDate, @BranchID, @CashBoxID);

        SELECT SCOPE_IDENTITY();
    ";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@FullName", user.FullName);
                command.Parameters.AddWithValue("@Username", user.Username);
                command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                command.Parameters.AddWithValue("@RoleID", user.RoleID);
                command.Parameters.AddWithValue("@IsActive", user.IsActive);
                command.Parameters.AddWithValue("@CreatedDate", user.CreatedDate);
                command.Parameters.AddWithValue("@BranchID", user.BranchID);
                if (user.CashBoxID == null)
                    command.Parameters.AddWithValue("@CashBoxID", DBNull.Value);
                else
                    command.Parameters.AddWithValue("@CashBoxID", user.CashBoxID);
                connection.Open();

                object result = command.ExecuteScalar();

                return result != null ? Convert.ToInt32(result) : -1;
            }
        }

        public static bool Update(User user)
        {
            string query = @"UPDATE Users SET
    FullName = @FullName,
    Username = @Username,
    RoleID = @RoleID,
    IsActive = @IsActive,
    BranchID = @BranchID,
    CashBoxID = @CashBoxID
WHERE UserID = @UserID
    ";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@FullName", user.FullName);
                command.Parameters.AddWithValue("@Username", user.Username);
                command.Parameters.AddWithValue("@RoleID", user.RoleID);
                command.Parameters.AddWithValue("@IsActive", user.IsActive);
                command.Parameters.AddWithValue("@BranchID", user.BranchID);
                command.Parameters.AddWithValue("@UserID", user.UserID);
                if (user.CashBoxID == null)
                    command.Parameters.AddWithValue("@CashBoxID", DBNull.Value);
                else
                    command.Parameters.AddWithValue("@CashBoxID", user.CashBoxID);

                connection.Open();

                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }
        public static bool UsernameExistsForAnotherUser(string username, int userId)
        {
            string query = @"
        SELECT 1 FROM Users
        WHERE Username = @Username
        AND UserID <> @UserID
    ";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@UserID", userId);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null;
            }
        }

        public static bool SetUserActiveStatus(int userId, bool isActive)
        {
            string query = @"
        UPDATE Users
        SET IsActive = @IsActive
        WHERE UserID = @UserID
    ";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@IsActive", isActive);
                command.Parameters.AddWithValue("@UserID", userId);

                connection.Open();

                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }

        public static string GetPasswordHash(int userId)
        {
            string query = @"
        SELECT PasswordHash
        FROM Users
        WHERE UserID = @UserID
    ";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserID", userId);

                connection.Open();

                object result = command.ExecuteScalar();

                return result != null ? result.ToString() : null;
            }
        }
        public static bool ChangePassword(int userId, string passwordHash)
        {
            string query = @"
        UPDATE Users
        SET PasswordHash = @PasswordHash
        WHERE UserID = @UserID
    ";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                command.Parameters.AddWithValue("@UserID", userId);

                connection.Open();

                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }
        public static bool UsernameExists(string username)
        {
            string query = "SELECT 1 FROM Users WHERE UserName = @UserName";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserName", username);

                connection.Open();
                object result = command.ExecuteScalar();

                return result != null;
            }
        }

        public static bool UserIDExists(int UserID)
        {
            string query = "SELECT 1 FROM Users WHERE UserID = @UserID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserID", UserID);

                connection.Open();
                object result = command.ExecuteScalar();

                return result != null;
            }
        }

        public static User GetUserByUserName(string username)
        {
            User user = null;

            string query = @"
                SELECT UserID, FullName, Username, PasswordHash,
                RoleID, IsActive, CreatedDate, BranchID, CashBoxID
                FROM Users
                WHERE Username = @Username
                ";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Username", username);

                connection.Open();
                try
                {

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User
                            {
                                UserID = (int)reader["UserID"],
                                FullName = (string)reader["FullName"],
                                Username = (string)reader["Username"],
                                PasswordHash = (string)reader["PasswordHash"],
                                RoleID = (int)reader["RoleID"],
                                IsActive = (bool)reader["IsActive"],
                                CreatedDate = (DateTime)reader["CreatedDate"],
                                BranchID = (int)reader["BranchID"],
                                CashBoxID = reader["CashBoxID"] == DBNull.Value ? null : (int?)reader["CashBoxID"]
                            };
                        }
                    }
                }
                catch (SqlException ex)
                {
                    // أخطاء قاعدة البيانات
                    Console.WriteLine("Database error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    // أي خطأ ثاني
                    Console.WriteLine("General error: " + ex.Message);
                }
            }

            return user;
        }

        public static User GetUserById(int userId)
        {
            User user = null;

            string query = @"SELECT UserID, FullName, Username, PasswordHash,
       RoleID, IsActive, CreatedDate, BranchID, CashBoxID
FROM Users
WHERE UserID = @UserID
    ";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserID", userId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new User
                        {
                            UserID = (int)reader["UserID"],
                            FullName = (string)reader["FullName"],
                            Username = (string)reader["Username"],
                            PasswordHash = (string)reader["PasswordHash"],
                            RoleID = (int)reader["RoleID"],
                            IsActive = (bool)reader["IsActive"],
                            CreatedDate = (DateTime)reader["CreatedDate"],
                            BranchID = (int)reader["BranchID"],
                            CashBoxID = reader["CashBoxID"] == DBNull.Value ? null : (int?)reader["CashBoxID"]
                        };
                    }
                }
            }

            return user;
        }


public static List<User> GetAllUsers()
    {
        List<User> users = new List<User>();

        string query = @"SELECT UserID, FullName, Username, PasswordHash,
       RoleID, IsActive, CreatedDate, BranchID, CashBoxID
FROM Users
    ";

        using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            connection.Open();

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    users.Add(new User
                    {
                        UserID = (int)reader["UserID"],
                        FullName = (string)reader["FullName"],
                        Username = (string)reader["Username"],
                        PasswordHash = (string)reader["PasswordHash"],
                        RoleID = (int)reader["RoleID"],
                        IsActive = (bool)reader["IsActive"],
                        CreatedDate = (DateTime)reader["CreatedDate"],
                        BranchID = (int)reader["BranchID"],
                        CashBoxID = reader["CashBoxID"] == DBNull.Value ? null : (int?)reader["CashBoxID"]
                    });
                }
            }
        }

        return users;
    }
}
}
