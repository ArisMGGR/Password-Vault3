using Microsoft.Data.Sqlite;
using Microsoft.Maui.ApplicationModel.Communication;
using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using Vault.DB_General;

namespace Vault;

public partial class AddNewItemsForm : ContentPage
{
    DB_UploadData db_upload = new DB_UploadData();

    private string G_masterPassword;

    public AddNewItemsForm(string masterPassword)
    {
        InitializeComponent();
        G_masterPassword = masterPassword;
    }


    
    //FUNCTIONS         -----------------------------------------------------------------------------------------------------------------------
    
    private async void OnButtonClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ServiceEntry?.Text?.Trim()) || string.IsNullOrWhiteSpace(PasswordEntry?.Text))
        {
            await DisplayAlert("Error", "Service and Password cannot be empty.", "OK");
            return;
        }

        await db_upload.upload_vaultItem_Async(G_masterPassword, ServiceEntry?.Text?.Trim(), UsernameEntry?.Text?.Trim(), MailEntry?.Text?.Trim(), PasswordEntry?.Text, NotesEntry?.Text?.Trim(),this);

        // --- Clear inputs ---
        ServiceEntry.Text = "";
        UsernameEntry.Text = "";
        MailEntry.Text = "";
        PasswordEntry.Text = "";
        NotesEntry.Text = "";
    }
    
}
