using Fintech_Mobile.ViewModels;

namespace Fintech_Mobile.Views;

public partial class TransactionPage : ContentPage
{
	public TransactionPage(TransactionViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}