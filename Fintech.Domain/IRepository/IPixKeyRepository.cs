using Fintech.Domain.Entities;

namespace Fintech.Domain.IRepository;

public interface IPixKeyRepository
{
    Task<PixKeyEntyti> CreateAsync(PixKeyEntyti pk);
    Task<PixKeyEntyti> GetByIdAsync(long id);
    Task<IEnumerable<PixKeyEntyti>> GetByUserIdAsync(long userId);
    Task<IEnumerable<PixKeyEntyti>> GetAllPixKeysAsync();
    Task<PixKeyEntyti> UpdateAsync(PixKeyEntyti pk);
    Task<PixKeyEntyti> DeleteAsync(long id);
}
