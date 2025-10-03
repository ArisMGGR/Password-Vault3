using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;


namespace Vault.DB_General
{
    //DB_UploadData db_upload = new DB_UploadData();
    class DB_UploadData
    {
        ConnectDB connDB = new ConnectDB();
        General_Functions gf = new General_Functions();


        public async Task upload_vaultItem_Async(string masterPassword, string service, string username, string mail, string password, string notes, Page page)
        {
            string dbPath = connDB.get_db_path();

            try
            {
                int iterations = 200_000;

                // Encrypt the Item password using the master password
                (string encryptedBase64, string ivBase64, string saltBase64) = gf.get_encrypted_pw(masterPassword, password, iterations);


                // --- Open DB connection ---
                using var connection = new SqliteConnection($"Data Source={dbPath}");
                await connection.OpenAsync();

                // Create Vault table if it doesn't exist
                await db_create_user_table(connection);

                // Insert new vault item
                await db_insert_vault(connection, service, username, mail, encryptedBase64, ivBase64, saltBase64, iterations, notes);

                await page.DisplayAlert("Success", "Vault item saved.", "OK");
                
            }
            catch (Exception ex)
            {
                await page.DisplayAlert("Error", "Failed to save vault item.", "OK");
                System.Diagnostics.Debug.WriteLine(ex.ToString());
            }
        }


        // Create Vault table if it doesn't exist
        public async Task db_create_user_table(SqliteConnection connection)
        {
            var createTableCmd = connection.CreateCommand();
            createTableCmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Vault (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Service TEXT NOT NULL,
                    Username TEXT,
                    Mail TEXT,
                    PasswordEncrypted TEXT NOT NULL,
                    IV TEXT NOT NULL,
                    Salt TEXT NOT NULL,
                    KdfIterations INTEGER NOT NULL,
                    Notes TEXT,
                    CreatedAt TEXT NOT NULL
                );";
            await createTableCmd.ExecuteNonQueryAsync();
        }


        // Insert new vault item
        public async Task db_insert_vault(SqliteConnection connection, string service, string username, string mail, string encryptedBase64, string ivBase64, string saltBase64, int iterations, string notes)
        {
            var insertCmd = connection.CreateCommand();
            insertCmd.CommandText = @"
                INSERT INTO Vault
                (Service, Username, Mail, PasswordEncrypted, IV, Salt, KdfIterations, Notes, CreatedAt)
                VALUES (@service, @username, @mail, @password, @iv, @salt, @iterations, @notes, @createdAt);";

            insertCmd.Parameters.AddWithValue("@service", service);
            insertCmd.Parameters.AddWithValue("@username", string.IsNullOrEmpty(username) ? DBNull.Value : username);
            insertCmd.Parameters.AddWithValue("@mail", string.IsNullOrEmpty(mail) ? DBNull.Value : mail);
            insertCmd.Parameters.AddWithValue("@password", encryptedBase64);
            insertCmd.Parameters.AddWithValue("@iv", ivBase64);
            insertCmd.Parameters.AddWithValue("@salt", saltBase64);
            insertCmd.Parameters.AddWithValue("@iterations", iterations);
            insertCmd.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? DBNull.Value : notes);
            insertCmd.Parameters.AddWithValue("@createdAt", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"));

            await insertCmd.ExecuteNonQueryAsync();
        }


        public async Task DropAllTablesAsync(Page page)
        {
            string dbPath = connDB.get_db_path();

            if (!File.Exists(dbPath))
            {
                await page.DisplayAlert("Error", "Database file not found.", "OK");
                return;
            }

            try
            {
                using var connection = new SqliteConnection($"Data Source={dbPath}");
                await connection.OpenAsync();

                // --- Get all user tables (ignore system tables) ---
                var getTablesCmd = connection.CreateCommand();
                getTablesCmd.CommandText = @"
            SELECT name 
            FROM sqlite_master 
            WHERE type='table' AND name NOT LIKE 'sqlite_%';";

                using var reader = await getTablesCmd.ExecuteReaderAsync();
                var tableNames = new List<string>();

                while (await reader.ReadAsync())
                {
                    if (!reader.IsDBNull(0))
                        tableNames.Add(reader.GetString(0));
                }

                // --- Drop tables safely ---
                foreach (var table in tableNames)
                {
                    try
                    {
                        var dropCmd = connection.CreateCommand();
                        dropCmd.CommandText = $"DROP TABLE IF EXISTS [{table}];";
                        await dropCmd.ExecuteNonQueryAsync();
                        System.Diagnostics.Debug.WriteLine($"Dropped table: {table}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to drop table {table}: {ex}");
                    }
                }

            }
            catch (Exception ex)
            {
                await page.DisplayAlert("Error", "Failed to drop tables.", "OK");
                System.Diagnostics.Debug.WriteLine(ex.ToString());
            }
        }


        public async Task UpdateVaultItemAsync(VaultItem item, string masterKey, string service, string username, string mail, string notes, string password,Page page)
        {
            string dbPath = connDB.get_db_path();


            if (string.IsNullOrWhiteSpace(service) || string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Service and Password cannot be empty.");
            }

            try
            {
                int iterations = 200_000;

                // Encrypt the password using master key
                (string encryptedBase64, string ivBase64, string saltBase64) = gf.get_encrypted_pw(masterKey, password, iterations);

                using var connection = new SqliteConnection($"Data Source={dbPath}");
                await connection.OpenAsync();

                // Update the existing vault item by Id
                var cmd = connection.CreateCommand();
                cmd.CommandText = @"
            UPDATE Vault
            SET Service = @service,
                Username = @username,
                Mail = @mail,
                Notes = @notes,
                PasswordEncrypted = @password,
                IV = @iv,
                Salt = @salt,
                KdfIterations = @iters
            WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@service", service);
                cmd.Parameters.AddWithValue("@username", username ?? "");
                cmd.Parameters.AddWithValue("@mail", mail ?? "");
                cmd.Parameters.AddWithValue("@notes", notes ?? "");
                cmd.Parameters.AddWithValue("@password", encryptedBase64);
                cmd.Parameters.AddWithValue("@iv", ivBase64);
                cmd.Parameters.AddWithValue("@salt", saltBase64);
                cmd.Parameters.AddWithValue("@iters", iterations);
                cmd.Parameters.AddWithValue("@id", item.Id);

                await cmd.ExecuteNonQueryAsync();

                await page.Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating vault item: {ex}");
                throw;
            }
        }
    
    
        public async Task DeleteVaultItemAsync(Page page,string service,int id)
        {
            bool confirm = await page.DisplayAlert("Confirm Delete",
                                          $"Are you sure you want to delete {service}?",
                                          "Yes", "No");
            if (!confirm) return;

            try
            {
                string dbPath = connDB.get_db_path();
                var connectionString = $"Data Source={dbPath}";
                using var connection = new SqliteConnection(connectionString);
                await connection.OpenAsync();

                string deleteQuery = "DELETE FROM Vault WHERE Id = @Id";
                using var cmd = new SqliteCommand(deleteQuery, connection);
                cmd.Parameters.AddWithValue("@Id", id);

                int rowsAffected = await cmd.ExecuteNonQueryAsync();

                if (rowsAffected > 0)
                {
                    await page.DisplayAlert("Success", "Item deleted.", "OK");
                    await page.Navigation.PopAsync(); // go back to previous page
                }
                else
                {
                    await page.DisplayAlert("Error", "Failed to delete item.", "OK");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Delete failed: {ex}");
                await page.DisplayAlert("Error", "An error occurred while deleting.", "OK");
            }
        }
    }
}
