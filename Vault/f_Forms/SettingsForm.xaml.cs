using Microsoft.Data.Sqlite;
using System.Text;
using Vault.DB_General;
using Vault.Functions;

namespace Vault.Forms;

public partial class SettingsForm : ContentPage
{
    ConnectDB connDB = new ConnectDB();
    Login_RegisterHandling lrh = new Login_RegisterHandling();
    DB_UploadData db_upload = new DB_UploadData();
    public SettingsForm()
	{
		InitializeComponent();
	}

    private async void OnDeleteClick(object sender, EventArgs e)
    {
        try
        {
            // Prompt the user for their username
            string username = await DisplayPromptAsync(
                "Confirm Deletion",
                "Enter your username:",
                "OK", "Cancel",
                placeholder: "Username",
                maxLength: 50);

            if (string.IsNullOrWhiteSpace(username))
                return; // user canceled or left empty

            // Prompt the user for their password (masked)
            string password = await DisplayPromptAsync(
            "Confirm Deletion",
            "Enter your password:",
            "OK", "Cancel",
            placeholder: "Password",
            maxLength: 50,
            keyboard: Keyboard.Text
        );

            // Prompt the user for their password (masked)
            string password2 = await DisplayPromptAsync(
            "Confirm Deletion",
            "Re-enter your password:",
            "OK", "Cancel",
            placeholder: "Password",
            maxLength: 50,
            keyboard: Keyboard.Text
        );

            if (password2 != password)
            {
                await DisplayAlert("Error", "Wrong username or password.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
                return; // user canceled or left empty

            // Verify credentials
            bool verified = await lrh.verify_user_credentials(username, password);

            if (verified)
            {
                bool confirm = await DisplayAlert(
                    "Warning",
                    "Are you sure you want to delete all tables? This cannot be undone.",
                    "Yes", "No");

                if (confirm)
                {
                    await db_upload.DropAllTablesAsync(this);
                    await DisplayAlert("Success", "All tables deleted.", "OK");
                    Application.Current.Quit();
                }
            }
            else
            {
                await DisplayAlert("Error", "Wrong username or password.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }




    











    //TESTTTT ------------------------------------------------------------------------------------------------------


    private async void OnShowUsersClicked(object sender, EventArgs e)
    {
        string dbPath = connDB.get_db_path();

        // Call your PrintUsers function
        await PrintUsers(dbPath, this);
    }


    public static async Task PrintUsers(string dbPath, Page page)
    {
        if (!File.Exists(dbPath))
        {
            await page.DisplayAlert("Error", $"Database file not found:\n{dbPath}", "OK");
            return;
        }

        try
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            await connection.OpenAsync();

            // Check that Users table exists
            using (var checkCmd = connection.CreateCommand())
            {
                checkCmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='Users';";
                var tableName = await checkCmd.ExecuteScalarAsync();
                if (tableName == null)
                {
                    await page.DisplayAlert("Error", "Table 'Users' not found in the database.", "OK");
                    return;
                }
            }

            const string query = "SELECT Id, Username, PasswordHash, Salt, KdfIterations, CreatedAt FROM Users;";
            using var command = connection.CreateCommand();
            command.CommandText = query;

            using var reader = await command.ExecuteReaderAsync();
            var sb = new StringBuilder();
            sb.AppendLine("Users Table:");

            if (!reader.HasRows)
            {
                sb.AppendLine("(no rows)");
            }

            while (await reader.ReadAsync())
            {
                int id = reader.IsDBNull(0) ? -1 : reader.GetInt32(0);
                string username = reader.IsDBNull(1) ? "<NULL>" : reader.GetString(1);
                string hash = reader.IsDBNull(2) ? "<NULL>" : reader.GetString(2);

                string saltText = "<NULL>";
                if (!reader.IsDBNull(3))
                {
                    try
                    {
                        var saltBytes = reader.GetFieldValue<byte[]>(3);
                        saltText = saltBytes != null ? BitConverter.ToString(saltBytes) : "<NULL>";
                    }
                    catch
                    {
                        long len = reader.GetBytes(3, 0, null, 0, 0);
                        var saltBytes = new byte[len];
                        reader.GetBytes(3, 0, saltBytes, 0, (int)len);
                        saltText = BitConverter.ToString(saltBytes);
                    }
                }

                int iterations = reader.IsDBNull(4) ? 0 : reader.GetInt32(4);
                string createdAt = reader.IsDBNull(5) ? "<NULL>" : reader.GetString(5);

                sb.AppendLine($"ID: {id}, Username: {username}, Hash: {hash}, Salt: {saltText}, Iterations: {iterations}, CreatedAt: {createdAt}");
            }

            await page.DisplayAlert("Users", sb.ToString(), "OK");
        }
        catch (Exception ex)
        {
            await page.DisplayAlert("DB error", ex.Message, "OK");
            System.Diagnostics.Debug.WriteLine(ex.ToString());
        }
    }




    private async void OnPrintVault(object sender, EventArgs e)
    {
        await PrintVaultTableAsync();
    }


    private async Task PrintVaultTableAsync()
    {
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "vault.sqlite");

        if (!File.Exists(dbPath))
        {
            await DisplayAlert("Error", "Database file not found.", "OK");
            return;
        }

        try
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            await connection.OpenAsync();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Service, Username, Mail, PasswordEncrypted, IV, Salt, KdfIterations, Notes, CreatedAt FROM Vault;";

            using var reader = await cmd.ExecuteReaderAsync();

            System.Diagnostics.Debug.WriteLine("------ VAULT TABLE ------");

            while (await reader.ReadAsync())
            {
                int id = reader.GetInt32(0);
                string service = reader.IsDBNull(1) ? "" : reader.GetString(1);
                string username = reader.IsDBNull(2) ? "" : reader.GetString(2);
                string mail = reader.IsDBNull(3) ? "" : reader.GetString(3);
                string passwordEncrypted = reader.IsDBNull(4) ? "" : reader.GetString(4);
                string iv = reader.IsDBNull(5) ? "" : reader.GetString(5);
                string salt = reader.IsDBNull(6) ? "" : reader.GetString(6);
                int kdfIterations = reader.IsDBNull(7) ? 0 : reader.GetInt32(7);
                string notes = reader.IsDBNull(8) ? "" : reader.GetString(8);
                string createdAt = reader.IsDBNull(9) ? "" : reader.GetString(9);

                System.Diagnostics.Debug.WriteLine(
                    $"Id={id}, Service={service}, Username={username}, Mail={mail}, PasswordEncrypted={passwordEncrypted}, IV={iv}, Salt={salt}, Iterations={kdfIterations}, Notes={notes}, CreatedAt={createdAt}"
                );
            }

            System.Diagnostics.Debug.WriteLine("------ END VAULT TABLE ------");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Failed to print vault table.", "OK");
            System.Diagnostics.Debug.WriteLine(ex.ToString());
        }
    }


}