namespace Fintech.Application.UseCases.CryptoWallet.GetBalance;

public class GetBalanceResponse
{
    public long AcountId { get; set; }
    public decimal Balance { get; set; }
}
