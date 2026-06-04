using Fintech.Domain.Entities;
using Fintech.Domain.Enum;
using Fintech.Domain.IRepository;

namespace Fintech.Application.UseCases.PixKey.RegisterPixkey;

public class RegisterPixKeyUseCase
{
    private readonly IPixKeyRepository _pixKeyRepository;
    public RegisterPixKeyUseCase(IPixKeyRepository pixKeyRepository)
    {
        _pixKeyRepository = pixKeyRepository;
    }
    public async Task<RegisterPixKeyResponse> ExecuteAsync(RegisterPixKeyResponse response)
    {
        var pixKey = new PixKeyEntyti
        {
            Id = response.Id,
            KeyType = Enum.Parse<PixKeyType>(response.KeyType),
            KeyValue = response.KeyValue,
            UserId = response.UserId
        };
        var createdPixKey = await _pixKeyRepository.CreateAsync(pixKey);
        return new RegisterPixKeyResponse
        {
            Id = createdPixKey.Id,
            KeyType = createdPixKey.KeyType.ToString(),
            KeyValue = createdPixKey.KeyValue,
            UserId = createdPixKey.UserId
        };
    }
}
