
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Fintech_Mobile.ViewModels;

public partial class TransactionViewModel : ObservableObject
{
    [ObservableProperty]
    private bool tipoBRL = true;

    [ObservableProperty]
    private string saldoDisponivel = "R$ 5.000,00";

    [ObservableProperty]
    private string simboloMoeda = "💵";

    [ObservableProperty]
    private string labelValor = "Valor em R$";

    [ObservableProperty]
    private string contaDestino = string.Empty;

    [ObservableProperty]
    private string valor = string.Empty;

    [ObservableProperty]
    private string descricao = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool hasError = false;

    [ObservableProperty]
    private bool hasSuccess = false;

    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private Color corFundoBRL = Color.FromArgb("#0f3460");

    [ObservableProperty]
    private Color corBordaBRL = Color.FromArgb("#00d4ff");

    [ObservableProperty]
    private Color corFundoCrypto = Color.FromArgb("#1e293b");

    [ObservableProperty]
    private Color corBordaCrypto = Color.FromArgb("#334155");
    [RelayCommand]
    private void SelecionarBRL()
    {
        TipoBRL = true;
        SaldoDisponivel = "R$ 5.000,00";
        SimboloMoeda = "💵";
        LabelValor = "Valor em R$";

        // ✅ Atualiza cores
        CorFundoBRL = Color.FromArgb("#0f3460");
        CorBordaBRL = Color.FromArgb("#00d4ff");
        CorFundoCrypto = Color.FromArgb("#1e293b");
        CorBordaCrypto = Color.FromArgb("#334155");
    }

    [RelayCommand]
    private void SelecionarCrypto()
    {
        TipoBRL = false;
        SaldoDisponivel = "₿ 0.00234";
        SimboloMoeda = "₿";
        LabelValor = "Valor em BTC";

        // ✅ Atualiza cores
        CorFundoBRL = Color.FromArgb("#1e293b");
        CorBordaBRL = Color.FromArgb("#334155");
        CorFundoCrypto = Color.FromArgb("#1a1a0f");
        CorBordaCrypto = Color.FromArgb("#f7931a");
    }

    [RelayCommand]
    private async Task Confirmar()
    {
        hasError = false;
        hasSuccess = false;

        if (string.IsNullOrEmpty(contaDestino))
        {
            errorMessage = "Informe a conta destino.";
            hasError = true;
            return;
        }

        if (string.IsNullOrEmpty(valor) || valor == "0")
        {
            errorMessage = "Informe o valor da transação.";
            hasError = true;
            return;
        }

        isLoading = true;

        try
        {
            await Task.Delay(1500); // futuramente chama a API
            hasSuccess = true;

            // Limpa os campos
            contaDestino = string.Empty;
            valor = string.Empty;
            descricao = string.Empty;
        }
        finally
        {
            isLoading = false;
        }
    }

    [RelayCommand]
    private async Task Voltar()
    {
        await Shell.Current.GoToAsync("..");
    }
}
