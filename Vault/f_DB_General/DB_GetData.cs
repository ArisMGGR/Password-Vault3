using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vault.DB_General
{
    // DB_GetData get_dataDB = new DB_GetData()

    class DB_GetData
    {
        ConnectDB connDB = new ConnectDB();

        public async Task<List<VaultItem>> get_all_passwords_data_Async()
        {
            var vaultItems = new List<VaultItem>();
            string dbPath = connDB.get_db_path();

            if (!File.Exists(dbPath))
            {
                throw new FileNotFoundException("Database not found.");
            }

            try
            {
                using var connection = new SqliteConnection($"Data Source={dbPath}");
                await connection.OpenAsync();

                var cmd = connection.CreateCommand();
                cmd.CommandText = @"
                    SELECT Id, Service, Username, Mail, PasswordEncrypted, IV, Salt, KdfIterations, Notes, CreatedAt 
                    FROM Vault 
                    ORDER BY Service ASC;
                ";

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    vaultItems.Add(new VaultItem
                    {
                        Id = reader.GetInt32(0),
                        Service = reader.IsDBNull(1) ? "<NULL>" : reader.GetString(1),
                        Username = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        Mail = reader.IsDBNull(3) ? "" : reader.GetString(3),
                        PasswordEncrypted = reader.IsDBNull(4) ? "" : reader.GetString(4),
                        IV = reader.IsDBNull(5) ? "" : reader.GetString(5),
                        Salt = reader.IsDBNull(6) ? "" : reader.GetString(6),
                        KdfIterations = reader.IsDBNull(7) ? 0 : reader.GetInt32(7),
                        Notes = reader.IsDBNull(8) ? "" : reader.GetString(8),
                        CreatedAt = reader.IsDBNull(9) ? "" : reader.GetString(9)
                    });
                }
            }
            catch (Exception ex)
            {
                // Bubble up exception to UI
                throw new Exception("Failed to load vault items.", ex);
            }

            return vaultItems;
        }
    

        //Users -> COUNT(*)
        public int GetTotalUserCount()
            {
                string dbPath = connDB.get_db_path();
                using var connection = new SqliteConnection($"Data Source={dbPath}");
                connection.Open();

                // Check if the Users table exists
                string checkTableQuery = "SELECT name FROM sqlite_master WHERE type='table' AND name='Users';";
                using (var checkCmd = new SqliteCommand(checkTableQuery, connection))
                {
                    var tableName = checkCmd.ExecuteScalar();
                    if (tableName == null)
                    {
                        // Table does not exist → no users
                        return 0;
                    }
                }

                // If table exists, count rows
                string query = "SELECT COUNT(*) FROM Users;";
                using (var cmd = new SqliteCommand(query, connection))
                {
                    object result = cmd.ExecuteScalar();
                    return (result != null) ? Convert.ToInt32(result) : 0;
                }
            }
        

        //Vault -> COUNT(*)
        public int GetTotalPasswordsCount()
        {
            string dbPath = connDB.get_db_path();
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            // Check if the Users table exists
            string checkTableQuery = "SELECT name FROM sqlite_master WHERE type='table' AND name='Vault';";
            using (var checkCmd = new SqliteCommand(checkTableQuery, connection))
            {
                var tableName = checkCmd.ExecuteScalar();
                if (tableName == null)
                {
                    // Table does not exist → no users
                    return 0;
                }
            }

            // If table exists, count rows
            string query = "SELECT COUNT(*) FROM Users;";
            using (var cmd = new SqliteCommand(query, connection))
            {
                object result = cmd.ExecuteScalar();
                return (result != null) ? Convert.ToInt32(result) : 0;
            }
        }
    }

}
