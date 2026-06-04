namespace Fintech.Application.UseCases.PixKey.UpdatePix;

public class UpdatePixKeyRequest
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string KeyType { get; set; }
    public string KeyValue { get; set; }
}
