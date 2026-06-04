using Fintech.Domain.Enum;

namespace Fintech.Application.UseCases.PixKey.RegisterPixkey;

public class RegisterPixKeyRequest
{
    public PixKeyType KeyType { get; set; }
    public string KeyValue { get; set; }
    public long UserId { get; set; }
}
