using BlueTech.Application.Orders.Commands.CreateOrder;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BlueTech.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CreateOrderResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateOrderResultDto>> Create(
        [FromBody] CreateOrderRequest? request,
        CancellationToken cancellationToken)
    {
        if (request?.Items is null || request.Items.Count == 0)
            return BadRequest("Danh sách sản phẩm không hợp lệ.");

        var command = new CreateOrderCommand(
            request.Items.Select(x => new CreateOrderItemDto(x.ProductId, x.Quantity)).ToList());
        var result = await sender.Send(command, cancellationToken);
        return Ok(result);
    }
}

public sealed record CreateOrderRequestItem(Guid ProductId, int Quantity);

public sealed record CreateOrderRequest(IReadOnlyList<CreateOrderRequestItem> Items);
