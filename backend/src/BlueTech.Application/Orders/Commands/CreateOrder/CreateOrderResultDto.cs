namespace BlueTech.Application.Orders.Commands.CreateOrder;

public sealed record CreateOrderResultDto(Guid OrderId, decimal TotalAmount);
