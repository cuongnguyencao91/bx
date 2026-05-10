using BlueTech.Domain.Entities;
using BlueTech.Domain.Repositories;
using BlueTech.Infrastructure.Persistence;

namespace BlueTech.Infrastructure.Repositories;

public sealed class OrderRepository(BlueTechDbContext dbContext) : IOrderRepository
{
    public Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        dbContext.Orders.Add(order);
        return Task.CompletedTask;
    }
}
