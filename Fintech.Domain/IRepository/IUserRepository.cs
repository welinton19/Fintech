using Fintech.Domain.Entities;

namespace Fintech.Domain.IRepository;

public interface IUserRepository
{
    Task<User> CreateAsync(User user);
    Task<User> GetByIdAsync(long id);
    Task<IEnumerable<User>> GetAllUsersAsync(User user);
    Task<User> GetByEmailAsync(string email);
    Task<User> GetByCpfAsync(string cpf);
    Task<User> UpdateAsync(User user);
    Task<User> DeleteAsync(long id);
}
