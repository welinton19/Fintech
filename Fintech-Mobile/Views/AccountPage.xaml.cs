using Fintech_Mobile.ViewModels;

namespace Fintech_Mobile.Views;

public partial class AccountPage : ContentPage
{
	public AccountPage(AccountViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}