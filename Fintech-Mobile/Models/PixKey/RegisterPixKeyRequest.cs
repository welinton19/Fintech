namespace Fintech_Mobile.Models.PixKey;

public enum PixKeyType
{
    CPF,
    EMAIL,
    PHONE,
    
}
public class RegisterPixKeyRequest
{
    public long UserId { get; set; }
    public PixKeyType KeyType { get; set; }
    public string KeyValue { get; set; } = string.Empty;
}
