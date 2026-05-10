using BlueTech.Domain.Entities;

namespace BlueTech.Domain.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken cancellationToken = default);
}
