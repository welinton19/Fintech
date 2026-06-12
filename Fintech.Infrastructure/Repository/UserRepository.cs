using Fintech.Domain.Entities;
using Fintech.Domain.IRepository;
using Fintech.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Fintech.Infrastructure.Repository;

public class UserRepository : IUserRepository
{
    private readonly FintechDbContext _context;

    public UserRepository(FintechDbContext context)
    {
        _context = context;
    }

    public async Task<User> CreateAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> DeleteAsync(long id)
    {
        await _context.Users.FindAsync(id);
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return null;
        }
        return user;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync() 
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User> GetByCpfAsync(string cpf)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Cpf == cpf);
    }

    public async Task<User> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User> GetByIdAsync(long id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User> UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }
}
