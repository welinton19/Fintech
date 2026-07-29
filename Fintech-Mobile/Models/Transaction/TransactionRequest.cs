namespace Fintech_Mobile.Models.Transaction;

public class TransactionRequest
{
    public long FromAccountId { get; set; }
    public long ToAccountId { get; set; }
    public decimal Amount { get; set; }
}
