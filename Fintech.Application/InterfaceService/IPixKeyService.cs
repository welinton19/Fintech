using Fintech.Application.UseCases.PixKey.GetPixkeybyuser;
using Fintech.Application.UseCases.PixKey.RegisterPixkey;
using Fintech.Application.UseCases.PixKey.UpdatePix;

namespace Fintech.Application.InterfaceService;

public interface IPixKeyService
{
    Task<RegisterPixKeyResponse> RegisterPixKeyAsync(RegisterPixKeyRequest request);
    Task<RegisterPixKeyResponse> GetPixKeyByIdAsync(long id);
    Task<IEnumerable<GetPixKeyByUseResponse>> GetPixKeysByUserIdAsync(long userId); 
    Task<RegisterPixKeyResponse> UpdatePixKeyAsync(UpdatePixKeyRequest request);
    Task<bool> DeletePixKeyAsync(long id);
}
