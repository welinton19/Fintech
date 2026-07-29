namespace Fintech_Mobile.Models.PixKey;

public class RegisterPixKeyResponse
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string KeyType { get; set; } = string.Empty;
    public string KeyValue { get; set; } = string.Empty;
}
