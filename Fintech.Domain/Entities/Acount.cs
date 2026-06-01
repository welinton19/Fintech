namespace Fintech.Domain.Entities;

public class Acount
{
    public long Id { get; set; }
    public long UserId { get; set; }
   
    public string Currency {  get; set; }
    public decimal Balance { get; set; }
    public bool IsActived { get; set; }
    public DateOnly CrateCount { get; set; }
    public User user { get; set; }
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();


    public Acount()
    {
        
    }

    public Acount(long id, 
        long userId, 
        string currency, 
        decimal balance, 
        bool isActived, 
        DateOnly crateCount, 
        User user,
        Transaction transaction 
        )
    {
        Id = id;
        UserId = userId;
        Currency = currency;
        Balance = balance;
        IsActived = isActived;
        CrateCount = crateCount;
        this.user = user;
        Transactions = new List<Transaction> { transaction };
    }
}
