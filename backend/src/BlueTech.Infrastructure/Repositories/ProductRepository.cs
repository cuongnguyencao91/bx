using BlueTech.Domain.Entities;
using BlueTech.Domain.Repositories;
using BlueTech.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlueTech.Infrastructure.Repositories;

public sealed class ProductRepository(BlueTechDbContext dbContext) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}
