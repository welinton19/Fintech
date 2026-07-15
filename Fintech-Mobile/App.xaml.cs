using Microsoft.Extensions.DependencyInjection;

namespace Fintech_Mobile
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }

        
    }
}