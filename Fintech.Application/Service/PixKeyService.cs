using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.PixKey.GetPixkeybyuser;
using Fintech.Application.UseCases.PixKey.RegisterPixkey;
using Fintech.Application.UseCases.PixKey.UpdatePix;
using Fintech.Domain.IRepository;

namespace Fintech.Application.Service;

public class PixKeyService : IPixKeyService
{
    private readonly IPixKeyRepository _pixKeyRepository;

    public PixKeyService(IPixKeyRepository pixKeyRepository)
    {
        _pixKeyRepository = pixKeyRepository;
    }

    public Task<bool> DeletePixKeyAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<RegisterPixKeyResponse> GetPixKeyByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<GetPixKeyByUseResponse>> GetPixKeysByUserIdAsync(long userId)
    {
        throw new NotImplementedException();
    }

    public Task<RegisterPixKeyResponse> RegisterPixKeyAsync(RegisterPixKeyRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<RegisterPixKeyResponse> UpdatePixKeyAsync(UpdatePixKeyRequest request)
    {
        throw new NotImplementedException();
    }
}
