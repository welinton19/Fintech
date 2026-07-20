namespace Fintech_Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("LoginPage", typeof(Views.LoginPage));
            Routing.RegisterRoute("HomePage", typeof(Views.HomePage));
            Routing.RegisterRoute("TransactionPage", typeof(Views.TransactionPage));
            Routing.RegisterRoute("CryptoWalletPage", typeof(Views.CryptoWalletPage));
            Routing.RegisterRoute("AccountPage", typeof(Views.AccountPage));
            Routing.RegisterRoute("UpdateProfilePage", typeof(Views.UpdateProfilePage));
            Routing.RegisterRoute("PixKeyPage", typeof(Views.PixKeyPage));
        }
    }
}
