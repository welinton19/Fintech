
namespace Fintech_Mobile.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly AuthService _authService;
    private readonly ApiService _apiService;

    public HomeViewModel(AuthService authService, ApiService apiService)
    {
        _authService = authService;
        _apiService = apiService;
    }

    [ObservableProperty] private string nomeUsuario = string.Empty;
    [ObservableProperty] private string saldoVisivel = "R$ 0,00";
    [ObservableProperty] private bool mostrandoSaldo = true;
    private decimal saldoReal = 0;

    public async Task InicializarAsync()
    {
        
        nomeUsuario = await _authService.GetUserNameAsync() ?? "Usuário";

        
        var userId = await _authService.GetUserIdAsync();
        var conta = await _apiService.GetAsync<AccountResponse>(
            $"api/Account/{userId}");

        if (conta != null)
        {
            saldoReal = conta.Balance;
            SaldoVisivel = $"R$ {saldoReal:N2}";
        }
    }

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
        => await Shell.Current.GoToAsync("TransactionPage");

    [RelayCommand]
    private async Task NavegarCrypto()
        => await Shell.Current.GoToAsync("CryptoWalletPage");

    [RelayCommand]
    private async Task NavegarPix()
        => await Shell.Current.GoToAsync("PixKeyPage");

    [RelayCommand]
    private async Task Logout()
    {
        await _authService.LogoutAsync();
        await Shell.Current.GoToAsync("//LoginPage");
    }
}