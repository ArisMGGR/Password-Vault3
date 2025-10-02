using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Vault.DB_General;

namespace Vault.Functions
{
    //Login_RegisterHandling lrh  = new Login_RegisterHandling();
    class Login_RegisterHandling
    {
        ConnectDB connDB = new ConnectDB();
        


        public async Task<bool> verify_user_credentials(string user_username_entry, string user_password_entry)
        {
            string dbPath = connDB.get_db_path();

            try
            {
                using var connection = new SqliteConnection($"Data Source={dbPath}");
                await connection.OpenAsync();

                var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT PasswordHash, Salt, KdfIterations FROM Users WHERE Username = @username;";
                cmd.Parameters.AddWithValue("@username", user_username_entry);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    string storedHash = reader.IsDBNull(0) ? null : reader.GetString(0);
                    string storedSalt = reader.IsDBNull(1) ? null : reader.GetString(1);
                    int iterations = reader.IsDBNull(2) ? 200_000 : reader.GetInt32(2);

                    if (storedHash != null && storedSalt != null &&
                        VerifyPassword(user_password_entry, storedHash, storedSalt, iterations))
                    {
                        // Password matches
                        return true;
                    }
                }

                // Username not found or password mismatch
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return false; // Treat exceptions as login failure
            }
        }


        // Verify the entered password against the stored hash and salt
        public static bool VerifyPassword(string password, string storedHashBase64, string storedSaltBase64, int iterations)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHashBase64) || string.IsNullOrEmpty(storedSaltBase64))
                return false;

            // Convert stored values from Base64 to byte[]
            byte[] salt = Convert.FromBase64String(storedSaltBase64);
            byte[] storedHash = Convert.FromBase64String(storedHashBase64);

            // Derive hash from the entered password using the same parameters
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            byte[] computedHash = pbkdf2.GetBytes(storedHash.Length);

            // Use FixedTimeEquals to prevent timing attacks
            return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
        }



        public async Task CreateUserAsync(string username, string password)
        {
            string dbPath = connDB.get_db_path();

            int Pbkdf2Iterations = 500_000;
            int SaltBytes = 32;
            int HashBytes = 64; 

            if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("username required", nameof(username));
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("password required", nameof(password));

            // --- generate salt ---
            byte[] salt = new byte[SaltBytes];
            RandomNumberGenerator.Fill(salt);

            // --- derive hash using PBKDF2 ---
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Pbkdf2Iterations, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(HashBytes);

            string saltBase64 = Convert.ToBase64String(salt);
            string hashBase64 = Convert.ToBase64String(hash);

            using var connection = new SqliteConnection($"Data Source={dbPath}");
            await connection.OpenAsync();

            // --- Create Users table if it doesn't exist ---
            var createTableCmd = connection.CreateCommand();
            createTableCmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS Users (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Username TEXT NOT NULL UNIQUE,
            PasswordHash TEXT NOT NULL,
            Salt TEXT NOT NULL,
            KdfIterations INTEGER NOT NULL,
            CreatedAt TEXT NOT NULL
        );";
            await createTableCmd.ExecuteNonQueryAsync();

            // --- Insert user ---
            var insert = connection.CreateCommand();
            insert.CommandText = @"
        INSERT INTO Users (Username, PasswordHash, Salt, KdfIterations, CreatedAt)
        VALUES (@username, @hash, @salt, @iters, @createdAt);";
            insert.Parameters.AddWithValue("@username", username);
            insert.Parameters.AddWithValue("@hash", hashBase64);
            insert.Parameters.AddWithValue("@salt", saltBase64);
            insert.Parameters.AddWithValue("@iters", Pbkdf2Iterations);
            insert.Parameters.AddWithValue("@createdAt", DateTime.UtcNow.ToString("o"));

            try
            {
                await insert.ExecuteNonQueryAsync();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // constraint failed (e.g., UNIQUE)
            {
                throw new InvalidOperationException("Username already exists.", ex);
            }
        }
    }
}
