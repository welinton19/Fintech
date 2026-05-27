using Fintech.Domain.Enum;

namespace Fintech.Domain.Entities;

public class PixKey
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public PixKeyType KeyType { get; set; }
    public string KeyValue { get; set; }
    public bool IsActived { get; set; }
    public DateOnly CreatedAt { get; set; }
    public User User { get; set; }

    public PixKey()
    {
        
    }

    public PixKey(
        long id, 
        long userId, 
        PixKeyType keyType, 
        string keyValue, 
        bool isActived
        )
    {
        Id = id;
        UserId = userId;
        KeyType = keyType;
        KeyValue = keyValue;
        IsActived = isActived;

    }
}
