using Fintech.Domain.IRepository;

namespace Fintech.Application.UseCases.PixKey.GetPixkeybyuser;

public class GetPixKeyByUserUseCase
{
    private readonly IPixKeyRepository _pixKeyRepository;
    public GetPixKeyByUserUseCase(IPixKeyRepository pixKeyRepository)
    {
        _pixKeyRepository = pixKeyRepository;
    }
    public async Task<IEnumerable<GetPixKeyByUseResponse>> ExecuteAsync(long userId)
    {
        var pixKeys = await _pixKeyRepository.GetByUserIdAsync(userId);
        return pixKeys.Select(p => new GetPixKeyByUseResponse
        {
            Id = p.Id,
            KeyType = p.KeyType.ToString(),
            KeyValue = p.KeyValue,
            UserId = p.UserId
        });
    }
}
