using Fintech_Mobile.ViewModels;

namespace Fintech_Mobile.Views;

public partial class PixKeyPage : ContentPage
{
	public PixKeyPage(PixKeyViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}