namespace Fintech.Domain.IRepository;

public interface IUnitOfWork
{
    Task CommitAsync();
}
