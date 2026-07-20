using Fintech_Mobile.ViewModels;

namespace Fintech_Mobile.Views;

public partial class CryptoWalletPage : ContentPage
{
	public CryptoWalletPage(CryptoWalletViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}