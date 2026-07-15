using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Fintech_Mobile.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private bool hasError = false;

    [RelayCommand]
    private async Task Login()
    {
        
        IsLoading = true;
        HasError = false;

        try
        {
            // futuramente chama a API
            await Task.Delay(1500);

            if (Email == "teste@fintech.com" && Password == "123456")
            await Shell.Current.GoToAsync("//HomePage");
            else
            {
                ErrorMessage = "Email ou senha inválidos.";
                HasError = true;
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task NavegarCadastro()
    {
        await Shell.Current.GoToAsync("//CadastroPage");
    }
}

