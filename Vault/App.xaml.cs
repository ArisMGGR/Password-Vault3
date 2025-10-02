namespace Vault
{
    public partial class App : Application
    {
        public App()
        {

            InitializeComponent();

            _ = InitializeDatabaseAsync();

          
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Set the startup page here
            return new Window(new NavigationPage(new LoginForm()));
        }

        private async Task InitializeDatabaseAsync()
        {
            string dbName = "vault.sqlite";
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, dbName);

            if (!File.Exists(dbPath))
            {
                using Stream source = await FileSystem.OpenAppPackageFileAsync(dbName);
                using FileStream destination = File.Create(dbPath);
                await source.CopyToAsync(destination);
            }
        }
    }
}