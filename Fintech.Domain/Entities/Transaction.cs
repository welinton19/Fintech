using Fintech.Domain.Enum;

namespace Fintech.Domain.Entities;

public class Transaction
{
    public long Id { get; set; }
    public long AcountId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
    public TypeTransaction Type { get; set; }
    public TransactionStatus Status { get; set; }
    public string DescriptionTransation { get; set; }
    public DateTime DateTransation { get; set; }
    public Acount Acount { get; set; }

    public Transaction()
    {
        
    }

    public Transaction(
        long id, 
        long acountId, 
        decimal amount, 
        string currency, 
        TypeTransaction type, 
        TransactionStatus status, 
        string descrptionTransation, 
         
        Acount acount
        )
    {
        Id = id;
        AcountId = acountId;
        Amount = amount;
        Currency = currency;
        Type = type;
        Status = status;
        DescriptionTransation = descrptionTransation;
        
        Acount = acount;
    }
}
