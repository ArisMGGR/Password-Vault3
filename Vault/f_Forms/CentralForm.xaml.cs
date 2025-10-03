using Microsoft.Data.Sqlite;
using System.Text;
using System.Xml.Serialization;
using Vault.DB_General;
using Vault.Forms;

namespace Vault;

public partial class CentralForm : ContentPage
{
    DB_GetData get_dataDB = new DB_GetData();
    string G_master_password;
	public CentralForm(string master_pw)
	{
		InitializeComponent();
        G_master_password = master_pw;
        set_elements();

    }




    //FORM ELEMENTS

    private void set_elements()
    {
        set_myPw_btn();
    }

    private void set_myPw_btn()
    {
        int total_Vaultitems_count = get_dataDB.GetTotalPasswordsCount();
        bool example = true; // Your condition

        if (total_Vaultitems_count>0)
            MyPwButton.IsVisible = true;
        else
            MyPwButton.IsVisible = false;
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

    protected override void OnAppearing()
    {
        base.OnAppearing();
        set_elements(); // refresh every time the page re-appears
    }



}