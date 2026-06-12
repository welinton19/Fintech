using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.PixKey.GetPixkeybyuser;
using Fintech.Application.UseCases.PixKey.RegisterPixkey;
using Fintech.Application.UseCases.PixKey.UpdatePix;
using Fintech.Domain.IRepository;

using PixKeyEntity = Fintech.Domain.Entities.PixKeyEntyti;

namespace Fintech.Application.Service;

public class PixKeyService : IPixKeyService
{
    private readonly IPixKeyRepository _pixKeyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PixKeyService(IPixKeyRepository pixKeyRepository, IUnitOfWork unitOfWork)
    {
        _pixKeyRepository = pixKeyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegisterPixKeyResponse> RegisterPixKeyAsync(RegisterPixKeyRequest request)
    {
        
        var chavesExistentes = await _pixKeyRepository.GetByUserIdAsync(request.UserId);
        if (chavesExistentes.Count() >= 3)
            throw new InvalidOperationException("Limite de 3 chaves Pix atingido.");

        
        if (chavesExistentes.Any(c => c.KeyType == request.KeyType))
            throw new InvalidOperationException("Você já possui uma chave deste tipo.");

        var pixKey = new PixKeyEntity
        {
            UserId = request.UserId,
            KeyType = request.KeyType,
            KeyValue = request.KeyValue,
            IsActived = true,
            CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
        };

        await _pixKeyRepository.CreateAsync(pixKey);
        await _unitOfWork.CommitAsync();

        return new RegisterPixKeyResponse
        {
            Id = pixKey.Id,
            UserId = pixKey.UserId,
            KeyType = pixKey.KeyType.ToString(),
            KeyValue = pixKey.KeyValue
        };
    }

    public async Task<RegisterPixKeyResponse> GetPixKeyByIdAsync(long id)
    {
        var pixKey = await _pixKeyRepository.GetByIdAsync(id);
        if (pixKey == null)
            throw new KeyNotFoundException("Chave Pix não encontrada.");

        return new RegisterPixKeyResponse
        {
            Id = pixKey.Id,
            UserId = pixKey.UserId,
            KeyType = pixKey.KeyType.ToString(),
            KeyValue = pixKey.KeyValue
        };
    }

    public async Task<IEnumerable<GetPixKeyByUseResponse>> GetPixKeysByUserIdAsync(long userId)
    {
        var pixKeys = await _pixKeyRepository.GetByUserIdAsync(userId);
        return pixKeys.Select(p => new GetPixKeyByUseResponse
        {
            Id = p.Id,
            UserId = p.UserId,
            KeyType = p.KeyType.ToString(),
            KeyValue = p.KeyValue
        });
    }

    public async Task<RegisterPixKeyResponse> UpdatePixKeyAsync(UpdatePixKeyRequest request)
    {
        var pixKey = await _pixKeyRepository.GetByIdAsync(request.Id);
        if (pixKey == null)
            throw new KeyNotFoundException("Chave Pix não encontrada.");

        pixKey.KeyValue = request.KeyValue;
        pixKey.KeyType = request.KeyType;

        await _pixKeyRepository.UpdateAsync(pixKey);
        await _unitOfWork.CommitAsync();

        return new RegisterPixKeyResponse
        {
            Id = pixKey.Id,
            UserId = pixKey.UserId,
            KeyType = pixKey.KeyType.ToString(),
            KeyValue = pixKey.KeyValue
        };
    }

    public async Task<bool> DeletePixKeyAsync(long id)
    {
        var pixKey = await _pixKeyRepository.GetByIdAsync(id);
        if (pixKey == null)
            throw new KeyNotFoundException("Chave Pix não encontrada.");

        await _pixKeyRepository.DeleteAsync(id);
        await _unitOfWork.CommitAsync();
        return true;
    }
}