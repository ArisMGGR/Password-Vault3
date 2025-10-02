using Microsoft.Data.Sqlite;
using System.Text;
using Vault.DB_General;
using Vault.Forms;

namespace Vault;

public partial class CentralForm : ContentPage
{
    string G_master_password;
	public CentralForm(string master_pw)
	{
		InitializeComponent();
        G_master_password = master_pw;
    }



    //FUNCTIONS
    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsForm()); 
    }


    private async void OnMyPwClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SeeAllVaultItemsForm(G_master_password));
    }


    private async void OnNewItemClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddNewItemsForm(G_master_password));
    }




}