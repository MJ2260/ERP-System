using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entities;

namespace MJERPDataLayer
{
    public class UserBranchesDAL
    {
        // 🔥 إضافة ربط
        public static bool Insert
        (
            int userID,
            int branchID
        )
        {
            string query = @"
            INSERT INTO UserBranches
            (
                UserID,
                BranchID
            )
            VALUES
            (
                @UserID,
                @BranchID
            )";

            using (SqlConnection connection =
                new SqlConnection
                (
                    clsDataSettings.ConnectionString
                ))

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue
                    ("@UserID", userID);

                command.Parameters.AddWithValue
                    ("@BranchID", branchID);

                connection.Open();

                int rows =
                    command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        // 🔥 حذف ربط
        public static bool Delete
        (
            int userID,
            int branchID
        )
        {
            string query = @"
            DELETE FROM UserBranches
            WHERE UserID = @UserID
            AND BranchID = @BranchID";

            using (SqlConnection connection =
                new SqlConnection
                (
                    clsDataSettings.ConnectionString
                ))

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue
                    ("@UserID", userID);

                command.Parameters.AddWithValue
                    ("@BranchID", branchID);

                connection.Open();

                int rows =
                    command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        // 🔥 حذف كل الفروع
        public static bool DeleteByUserID
        (
            int userID
        )
        {
            string query = @"
            DELETE FROM UserBranches
            WHERE UserID = @UserID";

            using (SqlConnection connection =
                new SqlConnection
                (
                    clsDataSettings.ConnectionString
                ))

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue
                    ("@UserID", userID);

                connection.Open();

                int rows =
                    command.ExecuteNonQuery();

                return rows > 0;
            }
        }

        // 🔥 جلب فروع المستخدم
        public static List<Branch>
            GetBranchesByUserID(int userID)
        {
            List<Branch> branches =
                new List<Branch>();

            string query = @"

            SELECT b.*
            FROM UserBranches ub

            INNER JOIN Branches b
                ON ub.BranchID = b.BranchID

            WHERE ub.UserID = @UserID";

            using (SqlConnection connection =
                new SqlConnection
                (
                    clsDataSettings.ConnectionString
                ))

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue
                    ("@UserID", userID);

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
                                (string)reader["Name"]
                        });
                    }
                }
            }

            return branches;
        }
    }
}