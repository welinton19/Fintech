
namespace Fintech_Mobile.ViewModels;

public partial class PixKeyViewModel : ObservableObject
{
    private readonly ApiService _apiService;
    private readonly AuthService _authService;

    public PixKeyViewModel(ApiService apiService, AuthService authService)
    {
        _apiService = apiService;
        _authService = authService;
    }

    [ObservableProperty] private string valorChave = string.Empty;
    [ObservableProperty] private string labelChave = "CPF";
    [ObservableProperty] private string placeholderChave = "000.000.000-00";
    [ObservableProperty] private string errorMessage = string.Empty;
    [ObservableProperty] private bool hasError = false;
    [ObservableProperty] private bool hasSuccess = false;

    private string _tipoSelecionado = "CPF";

    public string TipoSelecionado
    {
        get => _tipoSelecionado;
        set
        {
            _tipoSelecionado = value;
            OnPropertyChanged(nameof(CorFundoCPF));
            OnPropertyChanged(nameof(CorBordaCPF));
            OnPropertyChanged(nameof(CorFundoEmail));
            OnPropertyChanged(nameof(CorBordaEmail));
            OnPropertyChanged(nameof(CorFundoTelefone));
            OnPropertyChanged(nameof(CorBordaTelefone));
            AtualizarLabel();
        }
    }

    public Color CorFundoCPF => TipoSelecionado == "CPF"
        ? Color.FromArgb("#0f3460") : Color.FromArgb("#1e293b");
    public Color CorBordaCPF => TipoSelecionado == "CPF"
        ? Color.FromArgb("#00d4ff") : Color.FromArgb("#334155");
    public Color CorFundoEmail => TipoSelecionado == "Email"
        ? Color.FromArgb("#0f3460") : Color.FromArgb("#1e293b");
    public Color CorBordaEmail => TipoSelecionado == "Email"
        ? Color.FromArgb("#00d4ff") : Color.FromArgb("#334155");
    public Color CorFundoTelefone => TipoSelecionado == "Telefone"
        ? Color.FromArgb("#0f3460") : Color.FromArgb("#1e293b");
    public Color CorBordaTelefone => TipoSelecionado == "Telefone"
        ? Color.FromArgb("#00d4ff") : Color.FromArgb("#334155");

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

    [RelayCommand] private void SelecionarCPF() => TipoSelecionado = "CPF";
    [RelayCommand] private void SelecionarEmail() => TipoSelecionado = "Email";
    [RelayCommand] private void SelecionarTelefone() => TipoSelecionado = "Telefone";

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

        
        var keyType = TipoSelecionado switch
        {
            "CPF" => PixKeyType.CPF,
            "Email" => PixKeyType.EMAIL,
            "Telefone" => PixKeyType.PHONE,
            _ => PixKeyType.CPF
        };

        var userId = await _authService.GetUserIdAsync();

        
        var resultado = await _apiService.PostAsync<RegisterPixKeyResponse>(
            "api/PixKey/registrar",
            new RegisterPixKeyRequest
            {
                UserId = userId,
                KeyType = keyType,
                KeyValue = ValorChave
            });

        if (resultado != null)
        {
            HasSuccess = true;
            ValorChave = string.Empty;
        }
        else
        {
            ErrorMessage = "Erro ao cadastrar chave.";
            HasError = true;
        }
    }

    [RelayCommand]
    private async Task Voltar() => await Shell.Current.GoToAsync("..");
}