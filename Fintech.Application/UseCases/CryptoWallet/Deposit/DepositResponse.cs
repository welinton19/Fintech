namespace Fintech.Application.UseCases.CryptoWallet.Deposit;

public class DepositResponse
{
    public long WalletId { get; set; }
    public decimal NovoSaldo { get; set; }
    public decimal ValorDepositado { get; set; }
    public string Symbol { get; set; }
    public DateTime DepositadoEm { get; set; }
}
