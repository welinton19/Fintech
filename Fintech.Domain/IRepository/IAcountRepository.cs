using Fintech.Domain.Entities;

namespace Fintech.Domain.IRepository;

public interface IAcountRepository
{
    Task<Acount> CreateAsync(Acount acount);
    Task<Acount> GetByIdAsync(long id);
    Task<IEnumerable<Acount>> GetAllAcountsAsync();
    Task<Acount> UpdateAsync(Acount acount);
    Task<Acount> DeleteAsync(long id);
}
