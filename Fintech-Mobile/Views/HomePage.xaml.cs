using Fintech_Mobile.ViewModels;

namespace Fintech_Mobile.Views;

public partial class HomePage : ContentPage
{
	public HomePage(HomeViewModel viewModel)
	{
        InitializeComponent();
        BindingContext = viewModel;
    }
}