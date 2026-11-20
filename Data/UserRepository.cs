using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace GymManagementSystem.Data
{
    public class UserRepository
    {
        public User? Authenticate(string username, string passwordHash)
        {
            const string query = @"
                SELECT UserId, FullName, Username, PasswordHash, Role, IsActive, CreatedAt
                FROM Users
                WHERE Username = @Username
                  AND PasswordHash = @PasswordHash
                  AND IsActive = 1;";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Username", username.Trim());
            command.Parameters.AddWithValue("@PasswordHash", passwordHash);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            return new User
            {
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                Username = reader.GetString(reader.GetOrdinal("Username")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                Role = reader.GetString(reader.GetOrdinal("Role")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            };
        }
    }
}