using Microsoft.AspNetCore.Mvc;

namespace ArchitectureExamples.Rest;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetById(Guid id)
    {
        var order = id == Guid.Empty
            ? null
            : new OrderResponse(id, "Pending", "EUR", 129.00m);

        return order is null
            ? NotFound(new ProblemDetails
            {
                Title = "Order not found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"No order exists with id '{id}'."
            })
            : Ok(order);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult Create([FromBody] CreateOrderRequest request)
    {
        if (request.Items.Count == 0)
        {
            return ValidationProblem(new Dictionary<string, string[]>
            {
                ["items"] = ["At least one order item is required."]
            });
        }

        var created = new OrderResponse(Guid.NewGuid(), "Pending", request.Currency, 129.00m);

        return CreatedAtAction(nameof(GetById), new { id = created.OrderId }, created);
    }
}

public sealed record CreateOrderRequest(string CustomerId, string Currency, IReadOnlyList<OrderItemRequest> Items);
public sealed record OrderItemRequest(string Sku, int Quantity);
public sealed record OrderResponse(Guid OrderId, string Status, string Currency, decimal Total);
