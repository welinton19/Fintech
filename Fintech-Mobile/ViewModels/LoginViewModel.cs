using System.Windows.Input;
namespace Fintech_Mobile.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly AuthService _authService;

    public LoginViewModel(AuthService authService)
    {
        _authService = authService;
    }

    [ObservableProperty] private string email = string.Empty;
    [ObservableProperty] private string password = string.Empty;
    [ObservableProperty] private string errorMessage = string.Empty;
    [ObservableProperty] private bool isLoading = false;
    [ObservableProperty] private bool hasError = false;

    
    

    [RelayCommand]
    private async Task Login()
    {
        HasError = false;
        IsLoading = true;

        try
        {
            
            var result = await _authService.LoginAsync(new LoginRequest
            {
                Email = Email,
                Password = Password
            });

            if (result != null)
            {
                
                await Shell.Current.GoToAsync("//HomePage");
            }
            else
            {
                ErrorMessage = "Email ou senha inválidos.";
                HasError = true;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Erro ao conectar com o servidor.";
            HasError = true;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task NavegarCadastro()
    {
        await Shell.Current.GoToAsync("CadastroPage");
    }
}