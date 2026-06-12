using Fintech.Domain.Enum;

namespace Fintech.Application.UseCases.PixKey.UpdatePix;

public class UpdatePixKeyRequest
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public PixKeyType KeyType { get; set; }
    public string KeyValue { get; set; }
}
