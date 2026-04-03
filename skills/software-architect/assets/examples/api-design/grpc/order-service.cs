using Grpc.Core;

namespace ArchitectureExamples.Grpc;

public sealed class OrdersService : Orders.OrdersBase
{
    public override Task<OrderReply> GetOrder(GetOrderRequest request, ServerCallContext context)
    {
        if (request.OrderId == "missing")
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Order was not found."));
        }

        return Task.FromResult(new OrderReply
        {
            OrderId = request.OrderId,
            Status = "Pending",
            Currency = "EUR",
            Total = 129.00
        });
    }
}
