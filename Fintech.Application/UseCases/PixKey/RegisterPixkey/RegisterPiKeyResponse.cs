namespace Fintech.Application.UseCases.PixKey.RegisterPixkey;

public class RegisterPixKeyResponse
{
    public long Id { get; set; }
    public string KeyType { get; set; }
    public string KeyValue { get; set; }
    public long UserId { get; set; }
}
