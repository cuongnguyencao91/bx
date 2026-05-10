using BlueTech.Domain.Entities;
using BlueTech.Domain.Repositories;
using MediatR;

namespace BlueTech.Application.Orders.Commands.CreateOrder;

public sealed class CreateOrderCommandHandler(
    IProductRepository productRepository,
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOrderCommand, CreateOrderResultDto>
{
    public async Task<CreateOrderResultDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0)
            throw new InvalidOperationException("Giỏ hàng trống.");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CreatedAtUtc = DateTime.UtcNow
        };

        decimal total = 0;

        foreach (var line in request.Items)
        {
            if (line.Quantity <= 0)
                throw new InvalidOperationException("Số lượng phải lớn hơn 0.");

            var product = await productRepository.GetByIdAsync(line.ProductId, cancellationToken)
                ?? throw new InvalidOperationException($"Không tìm thấy sản phẩm {line.ProductId}.");

            var lineTotal = product.Price * line.Quantity;
            total += lineTotal;

            order.Items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                Quantity = line.Quantity,
                UnitPrice = product.Price,
                LineTotal = lineTotal
            });
        }

        order.TotalAmount = total;

        await orderRepository.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateOrderResultDto(order.Id, order.TotalAmount);
    }
}
