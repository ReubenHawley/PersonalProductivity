namespace ArchitectureExamples.Events;

public sealed record OrderPlaced(
    Guid EventId,
    Guid OrderId,
    string CustomerId,
    DateTimeOffset OccurredAtUtc,
    string CorrelationId,
    int SchemaVersion = 1);
