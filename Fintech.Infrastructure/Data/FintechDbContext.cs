using Fintech.Domain.Entities;
using Fintech.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Fintech.Infrastructure.Data;

public class FintechDbContext : IdentityDbContext<ApplicationUser, IdentityRole<long>, long>
{
    public FintechDbContext(DbContextOptions<FintechDbContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }

    public DbSet<Acount> Accounts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<PixKeyEntyti> PixKeys { get; set; }
    public DbSet<CryptoWallet> CryptoWallets { get; set; }
    public DbSet<CryptoTransaction> CryptoTransactions { get; set; }
    public DbSet<User> Users { get; set; }
}
