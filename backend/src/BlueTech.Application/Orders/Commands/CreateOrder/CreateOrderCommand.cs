using MediatR;

namespace BlueTech.Application.Orders.Commands.CreateOrder;

public sealed record CreateOrderCommand(IReadOnlyList<CreateOrderItemDto> Items) : IRequest<CreateOrderResultDto>;
