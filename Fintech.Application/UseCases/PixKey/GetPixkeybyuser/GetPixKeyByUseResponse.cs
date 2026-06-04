namespace Fintech.Application.UseCases.PixKey.GetPixkeybyuser;

public class GetPixKeyByUseResponse
{
    public long Id { get; set; }
    public string KeyType { get; set; }
    public string KeyValue { get; set; }
    public long UserId { get; set; }
}
