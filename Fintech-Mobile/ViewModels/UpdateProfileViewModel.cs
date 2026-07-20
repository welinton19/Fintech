
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Fintech_Mobile.ViewModels;

public partial class UpdateProfileViewModel : ObservableObject
{
    [ObservableProperty] private string nome = "Weinton Gomes";
    [ObservableProperty] private string email = "nenem@gmail.com";
    [ObservableProperty] private string telefone = "33987654321";
    [ObservableProperty] private string cidade = "Teófilo Otoni";
    [ObservableProperty] private string estado = "MG";
    [ObservableProperty] private string errorMessage = string.Empty;
    [ObservableProperty] private bool hasError = false;
    [ObservableProperty] private bool hasSuccess = false;
    [ObservableProperty] private bool isLoading = false;

    [RelayCommand]
    private async Task Salvar()
    {
        hasError = false;
        hasSuccess = false;

        if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(email))
        {
            errorMessage = "Nome e email são obrigatórios.";
            hasError = true;
            return;
        }

        isLoading = true;
        await Task.Delay(1000); // futuramente chama API
        isLoading = false;
        hasSuccess = true;
    }

    [RelayCommand]
    private async Task Voltar()
    {
        await Shell.Current.GoToAsync("..");
    }
}
