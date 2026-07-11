using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WalletTransfers.Application;

namespace WalletTransfers.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<WalletTransfersDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IMovementRepository, MovementRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
