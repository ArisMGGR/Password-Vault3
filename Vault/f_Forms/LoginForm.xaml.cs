namespace Vault;
using Microsoft.Data.Sqlite;
using Microsoft.Maui.Controls;
using System;
using System.Security.Cryptography;
using System.Text;
using Vault.DB_General;
using Vault.Functions;

public partial class LoginForm : ContentPage
{
    ConnectDB connDB = new ConnectDB();
    Login_RegisterHandling lrh  = new Login_RegisterHandling();
    DB_GetData get_dataDB = new DB_GetData();

    public LoginForm()
	{
		InitializeComponent();

        set_register_checkbox();

    }


    //FORM ELEMENTS

    private void set_register_checkbox()
    {

        int userCount = get_dataDB.GetTotalUserCount();

        RegisterRow.IsVisible = userCount < 1;
    }
    

    //FUNCTIONS     ----------------------------------------------------------------------------------------------------
    private async void OnLoginButtonClicked(object sender, EventArgs e)
    {
        string dbPath = connDB.get_db_path();

        System.Diagnostics.Debug.WriteLine("Password entered: " + PasswordEntry.Text);

        if (RegisterCheckBox.IsChecked)
        {
            await register_user();
        }
        else
        {
            //Login
            bool success = await lrh.verify_user_credentials(UsernameEntry.Text, PasswordEntry.Text);
            if (success)
            {
                await Navigation.PushAsync(new CentralForm(PasswordEntry.Text));
            }
            else
            {
                await DisplayAlert("Error", "Invalid username or password.", "OK");
            }
        }
    }



    //HELPER FUNCTIONS  ---------------------------------------------------------------------------------------------------
    private async Task register_user()
    {
        try
        {
            await lrh.CreateUserAsync(UsernameEntry.Text.Trim(), PasswordEntry.Text);
                
            await Navigation.PushAsync(new CentralForm(PasswordEntry.Text));
        }
        catch (InvalidOperationException ioe)
        {
            await DisplayAlert("Error", ioe.Message, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Registration failed.", "OK");
        }
    }


}