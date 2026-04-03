namespace ArchitectureExamples.Events;

public interface IProcessedMessageStore
{
    Task<bool> HasProcessedAsync(Guid eventId, CancellationToken cancellationToken);
    Task MarkProcessedAsync(Guid eventId, CancellationToken cancellationToken);
}

public interface INotificationGateway
{
    Task SendOrderConfirmationAsync(Guid orderId, string customerId, string correlationId, CancellationToken cancellationToken);
}

public sealed class OrderPlacedHandler
{
    private readonly IProcessedMessageStore _processedMessageStore;
    private readonly INotificationGateway _notificationGateway;

    public OrderPlacedHandler(IProcessedMessageStore processedMessageStore, INotificationGateway notificationGateway)
    {
        _processedMessageStore = processedMessageStore;
        _notificationGateway = notificationGateway;
    }

    public async Task HandleAsync(OrderPlaced message, CancellationToken cancellationToken)
    {
        if (await _processedMessageStore.HasProcessedAsync(message.EventId, cancellationToken))
        {
            return;
        }

        await _notificationGateway.SendOrderConfirmationAsync(
            message.OrderId,
            message.CustomerId,
            message.CorrelationId,
            cancellationToken);

        await _processedMessageStore.MarkProcessedAsync(message.EventId, cancellationToken);
    }
}
