using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Vault.DB_General;

namespace Vault;

public partial class ViewItemForm : ContentPage
{
    DB_UploadData db_upload = new DB_UploadData();
    ConnectDB connDB = new ConnectDB();
    private VaultItem G_Item;
    private string G_masterKey;

    public ViewItemForm(VaultItem item, string masterKey)
    {
        InitializeComponent();

        
        G_Item = item;
        G_masterKey = masterKey;

        set_elements();

        // Decrypt password safely
        PasswordEntry.Text = DecryptPassword(
            item.PasswordEncrypted,
            item.Salt,
            item.IV,
            masterKey,
            item.KdfIterations
        );
    }


    private void set_elements()
    {
        // Display plain text metadata
        ServiceEntry.Text = G_Item.Service;
        UsernameEntry.Text = G_Item.Username ?? "";
        MailEntry.Text = G_Item.Mail ?? "";
        NotesEntry.Text = G_Item.Notes ?? "";
    }



    private string DecryptPassword(string encryptedPasswordBase64,string saltBase64,string ivBase64,string masterKey,int iterations)
    {
        try
        {
            // Prevent null Base64 decoding
            if (string.IsNullOrEmpty(encryptedPasswordBase64) ||
                string.IsNullOrEmpty(saltBase64) ||
                string.IsNullOrEmpty(ivBase64))
            {
                return "<missing data>";
            }

            // Decode Base64
            byte[] salt = Convert.FromBase64String(saltBase64);
            byte[] iv = Convert.FromBase64String(ivBase64);
            byte[] encryptedBytes = Convert.FromBase64String(encryptedPasswordBase64);

            // Derive AES key
            using var pbkdf2 = new Rfc2898DeriveBytes(masterKey, salt, iterations, HashAlgorithmName.SHA256);
            byte[] key = pbkdf2.GetBytes(32); // AES 256-bit

            // AES decryption
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

            return Encoding.UTF8.GetString(decryptedBytes);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Decryption failed: {ex}");
            return "<decryption failed>";
        }
    }


    public async void OnUpdateClick(object sender, EventArgs e)
    {
        await db_upload.UpdateVaultItemAsync(G_Item, G_masterKey, ServiceEntry.Text?.Trim(), UsernameEntry.Text?.Trim(), MailEntry.Text?.Trim(), NotesEntry.Text?.Trim(), PasswordEntry.Text,this);
    }


    public async void OnDeleteClick(object sender, EventArgs e)
    {
        await db_upload.DeleteVaultItemAsync(this, G_Item.Service, G_Item.Id);
    }





}
