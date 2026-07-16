using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Fintech_Mobile.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    [ObservableProperty]
    private string saldoVisivel = "R$ 5.000,00";

    private bool mostrandoSaldo = true;
    private decimal saldoReal = 5000.00m;

    [RelayCommand]
    private void ToggleSaldo()
    {
        mostrandoSaldo = !mostrandoSaldo;
        SaldoVisivel = mostrandoSaldo
            ? $"R$ {saldoReal:N2}"
            : "••••••••";
    }

    [RelayCommand]
    private async Task NavegarTransacao()
    {
        await Shell.Current.GoToAsync("TransactionPage");
    }

    [RelayCommand]
    private async Task NavegarCrypto()
    {
        await Shell.Current.GoToAsync("CryptoWalletPage");
    }

    [RelayCommand]
    private async Task NavegarPix()
    {
        await Shell.Current.GoToAsync("PixKeyPage");
    }
}
