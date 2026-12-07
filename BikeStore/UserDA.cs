using System.Data;
using Microsoft.Data.SqlClient;

namespace BikeStore
{
    // Reads and saves employee logins through the uspUser stored procedures
    // (see Databasedocs/AppUser.sql).
    public class UserDA : BaseDA
    {
        // uspUserLogin: one user by username, or null if not found
        public static AppUser? GetUserByName(string userName)
        {
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new("dbo.uspUserLogin", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = userName.Trim();

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read())
                return null;

            return new AppUser
            {
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                UserName = reader.GetString(reader.GetOrdinal("UserName")),
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                EmailAddress = GetString(reader, "EmailAddress"),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                PasswordSalt = reader.GetString(reader.GetOrdinal("PasswordSalt")),
                Role = reader.GetString(reader.GetOrdinal("Role")),
                ModifiedDate = reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                IsNew = false
            };
        }

        // uspUserNameExists: true if the username is already taken
        public static bool UserNameExists(string userName)
        {
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new("dbo.uspUserNameExists", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = userName.Trim();

            connection.Open();
            return Convert.ToBoolean(command.ExecuteScalar());
        }

        // uspUserInsert: saves a new user and returns the new UserID.
        // A duplicate username throws SqlException number 2627.
        public static int InsertUser(AppUser user)
        {
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new("dbo.uspUserInsert", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = user.UserName.Trim();
            command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = user.FirstName.Trim();
            command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = user.LastName.Trim();
            command.Parameters.Add("@EmailAddress", SqlDbType.NVarChar, 50).Value =
                string.IsNullOrWhiteSpace(user.EmailAddress) ? DBNull.Value : user.EmailAddress.Trim();
            command.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 128).Value = user.PasswordHash;
            command.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, 50).Value = user.PasswordSalt;
            command.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = user.Role;

            connection.Open();
            user.UserID = Convert.ToInt32(command.ExecuteScalar());
            user.IsNew = false;
            return user.UserID;
        }

        // uspUserUpdatePassword: saves the user's new hash and salt.
        // Returns false if the username was not found.
        public static bool UpdatePassword(AppUser user)
        {
            using SqlConnection connection = GetConnection();
            using SqlCommand command = new("dbo.uspUserUpdatePassword", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = user.UserName.Trim();
            command.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 128).Value = user.PasswordHash;
            command.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, 50).Value = user.PasswordSalt;

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        // Reads a column that may be NULL
        private static string? GetString(SqlDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetString(i);
        }
    }
}