using BlueTech.Domain.Repositories;
using BlueTech.Infrastructure.Persistence;

namespace BlueTech.Infrastructure.Repositories;

public sealed class EfUnitOfWork(BlueTechDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
