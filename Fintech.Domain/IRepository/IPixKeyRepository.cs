using Fintech.Domain.Entities;

namespace Fintech.Domain.IRepository;

public interface IPixKeyRepository
{
    Task<PixKey> CreateAsync(PixKey pk);
    Task<PixKey> GetByIdAsync(long id);
    Task<IEnumerable<PixKey>> GetAllPixKeysAsync();
    Task<PixKey> UpdateAsync(PixKey pk);
    Task<PixKey> DeleteAsync(long id);
}
