using Microsoft.Data.Sqlite;
using System.Collections.ObjectModel;
using Vault.DB_General;

namespace Vault.Forms;

public partial class SeeAllVaultItemsForm : ContentPage
{
    DB_GetData get_dataDB = new DB_GetData();

    public ObservableCollection<VaultItem> VaultItems { get; set; } = new();

    string G_master_pw;

    public SeeAllVaultItemsForm(string master_pw)
	{
        InitializeComponent();
        G_master_pw = master_pw;

        // Bind collection to CollectionView
        VaultItemsCollection.ItemsSource = VaultItems;

        LoadVaultItems();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadVaultItems(); 
    }


    //FUNCTIONS         -----------------------------------------------------------------------------------------------------------------------
    private async void LoadVaultItems()
    {
        await LoadVaultItemsAsync();
    }


    private async void OnVaultItemButtonClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is VaultItem item)
        {
            await Navigation.PushAsync(new ViewItemForm(item, G_master_pw));
        }
    }


    private void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        string filter = e.NewTextValue?.Trim().ToLower() ?? "";

        List<VaultItem> filtered;

        if (string.IsNullOrEmpty(filter))
        {
            // Show all items
            filtered = VaultItems.ToList();
        }
        else
        {
            // Filter items by Service (case-insensitive)
            filtered = VaultItems
                .Where(item => !string.IsNullOrEmpty(item.Service) && item.Service.ToLower().Contains(filter))
                .ToList();
        }

        // Update the CollectionView
        VaultItemsCollection.ItemsSource = filtered;

        // Update the result count label
        ResultCountLabel.Text = filtered.Count.ToString();
    }


    //HELPER FUNCTIONS  -------------------------------------------------------------------------------------------------------------------

    private async Task LoadVaultItemsAsync()
    {
        try
        {
            // Get all items from the database
            var items = await get_dataDB.get_all_passwords_data_Async();

            // Clear current collection
            VaultItems.Clear();

            // Add all items to the ObservableCollection
            foreach (var item in items)
                VaultItems.Add(item);

            // Update the result count label AFTER adding items
            ResultCountLabel.Text = VaultItems.Count.ToString();
        }
        catch (FileNotFoundException)
        {
            await DisplayAlert("Error", "Database not found.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
            System.Diagnostics.Debug.WriteLine(ex.ToString());
        }
    }

}