using Fintech.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Fintech.Infrastructure.Factory;

public class FintechDbContextFactory : IDesignTimeDbContextFactory<FintechDbContext>
{
    public FintechDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FintechDbContext>();

        optionsBuilder.UseNpgsql("Host=localhost;Database=FintechDb;Username=postgres;Password=25bbg20lk@W");

        return new FintechDbContext(optionsBuilder.Options);
    }
}
