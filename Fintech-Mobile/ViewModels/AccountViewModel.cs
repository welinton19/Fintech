using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Fintech_Mobile.ViewModels;

public partial class AccountViewModel : ObservableObject
{
    [ObservableProperty]
    private bool isLoading = true;

    [ObservableProperty]
    private bool semConta = false;

    [ObservableProperty]
    private bool temConta = false;

    [ObservableProperty]
    private string saldo = "R$ 0,00";

    [ObservableProperty]
    private string agencia = "0001";

    [ObservableProperty]
    private string numeroConta = "12345-6";

    public async Task InicializarAsync()
    {
        isLoading = true;
        await Task.Delay(1500); // futuramente chama API
        isLoading = false;
        semConta = true; // muda conforme API retornar
        temConta = false;
    }

    [RelayCommand]
    private async Task CriarConta()
    {
        isLoading = true;
        await Task.Delay(1000);
        isLoading = false;
        saldo = "R$ 0,00";
        semConta = false;
        temConta = true;
    }

    [RelayCommand]
    private async Task Transferir()
    {
        await Shell.Current.GoToAsync("TransactionPage");
    }

    [RelayCommand]
    private async Task Atualizar()
    {
        await Shell.Current.GoToAsync("UpdateProfilePage");
    }

    [RelayCommand]
    private async Task Voltar()
    {
        await Shell.Current.GoToAsync("..");
    }
}
