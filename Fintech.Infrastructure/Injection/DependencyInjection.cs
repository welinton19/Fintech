using Fintech.Domain.IRepository;
using Fintech.Infrastructure.Auth.JwtService;
using Fintech.Infrastructure.Data;
using Fintech.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fintech.Infrastructure.Injection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FintechDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("FintechConnection"),
                (b => b.MigrationsAssembly(typeof(FintechDbContext).Assembly.FullName)));
        });

        services.AddScoped<JwtService>();
        services.AddScoped<IAcountRepository,AcountRepository>();
        services.AddScoped<ICryptoWalletRepository,CryptoWalletRepository>();
        services.AddScoped<IPixKeyRepository,PixKeyRepository>();
        services.AddScoped<IUserRepository,UserRepository>();
        services.AddScoped<ITransactionRepository,TransactionRepository>();
        services.AddScoped<ICryptoTransactionRepository,CryptoTransactionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();


        return services;
    }
}
