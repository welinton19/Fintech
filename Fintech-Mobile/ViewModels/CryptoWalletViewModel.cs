using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Fintech_Mobile.ViewModels;

public partial class CryptoWalletViewModel : ObservableObject
{
    [ObservableProperty]
    private string saldoBTC = "₿ 0.00234";

    [ObservableProperty]
    private string valorEmBRL = "R$ 818,00";

    [ObservableProperty]
    private string enderecoCarteira = "bc1qxy2kgdygjrsqtzq2n0yrf249...";

    [RelayCommand]
    private async Task Voltar()
    {
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task Depositar()
    {
        await Shell.Current.DisplayAlert("Depósito",
            "Funcionalidade em breve!", "OK");
    }

    [RelayCommand]
    private async Task Converter()
    {
        await Shell.Current.GoToAsync("TransactionPage");
    }
}
