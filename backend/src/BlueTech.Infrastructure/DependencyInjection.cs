using BlueTech.Domain.Repositories;
using BlueTech.Infrastructure.Persistence;
using BlueTech.Infrastructure.Persistence.Seed;
using BlueTech.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BlueTech.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\mssqllocaldb;Database=BlueTechDb;Trusted_Connection=True;MultipleActiveResultSets=true";

        services.AddDbContext<BlueTechDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        return services;
    }

    public static async Task EnsureDatabaseAndSeedAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<BlueTechDbContext>();
        await db.Database.EnsureCreatedAsync(cancellationToken);

        if (!await db.Products.AnyAsync(cancellationToken))
        {
            db.Products.AddRange(ProductSeed.Data);
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
