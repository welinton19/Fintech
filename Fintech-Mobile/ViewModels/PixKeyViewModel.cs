using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Fintech_Mobile.ViewModels;

public partial class PixKeyViewModel : ObservableObject
{
    [ObservableProperty] private string valorChave = string.Empty;
    [ObservableProperty] private string labelChave = "CPF";
    [ObservableProperty] private string placeholderChave = "000.000.000-00";
    [ObservableProperty] private string errorMessage = string.Empty;
    [ObservableProperty] private bool hasError = false;
    [ObservableProperty] private bool hasSuccess = false;

    // ✅ Usa string de cor em vez de Color
    private string _tipoSelecionado = "CPF";

    public string TipoSelecionado
    {
        get => _tipoSelecionado;
        set
        {
            _tipoSelecionado = value;
            // ✅ Notifica todas as propriedades de cor de uma vez
            OnPropertyChanged(nameof(CorFundoCPF));
            OnPropertyChanged(nameof(CorBordaCPF));
            OnPropertyChanged(nameof(CorFundoEmail));
            OnPropertyChanged(nameof(CorBordaEmail));
            OnPropertyChanged(nameof(CorFundoTelefone));
            OnPropertyChanged(nameof(CorBordaTelefone));
            AtualizarLabel();
        }
    }

    // ✅ Propriedades calculadas — sem [ObservableProperty]
    public Color CorFundoCPF => TipoSelecionado == "CPF"
        ? Color.FromArgb("#0f3460")
        : Color.FromArgb("#1e293b");

    public Color CorBordaCPF => TipoSelecionado == "CPF"
        ? Color.FromArgb("#00d4ff")
        : Color.FromArgb("#334155");

    public Color CorFundoEmail => TipoSelecionado == "Email"
        ? Color.FromArgb("#0f3460")
        : Color.FromArgb("#1e293b");

    public Color CorBordaEmail => TipoSelecionado == "Email"
        ? Color.FromArgb("#00d4ff")
        : Color.FromArgb("#334155");

    public Color CorFundoTelefone => TipoSelecionado == "Telefone"
        ? Color.FromArgb("#0f3460")
        : Color.FromArgb("#1e293b");

    public Color CorBordaTelefone => TipoSelecionado == "Telefone"
        ? Color.FromArgb("#00d4ff")
        : Color.FromArgb("#334155");

    private void AtualizarLabel()
    {
        LabelChave = TipoSelecionado switch
        {
            "CPF" => "CPF",
            "Email" => "E-mail",
            "Telefone" => "Telefone",
            _ => "Valor"
        };

        PlaceholderChave = TipoSelecionado switch
        {
            "CPF" => "000.000.000-00",
            "Email" => "email@exemplo.com",
            "Telefone" => "+55 11 99999-9999",
            _ => ""
        };
    }

    [RelayCommand]
    private void SelecionarCPF() => TipoSelecionado = "CPF";

    [RelayCommand]
    private void SelecionarEmail() => TipoSelecionado = "Email";

    [RelayCommand]
    private void SelecionarTelefone() => TipoSelecionado = "Telefone";

    [RelayCommand]
    private async Task Cadastrar()
    {
        HasError = false;
        HasSuccess = false;

        if (string.IsNullOrEmpty(ValorChave))
        {
            ErrorMessage = "Preencha o valor da chave.";
            HasError = true;
            return;
        }

        await Task.Delay(1000);
        HasSuccess = true;
        ValorChave = string.Empty;
    }

    [RelayCommand]
    private async Task Voltar()
    {
        await Shell.Current.GoToAsync("..");
    }
}