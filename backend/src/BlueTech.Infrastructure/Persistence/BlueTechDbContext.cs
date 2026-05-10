using BlueTech.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlueTech.Infrastructure.Persistence;

public sealed class BlueTechDbContext(DbContextOptions<BlueTechDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BlueTechDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
