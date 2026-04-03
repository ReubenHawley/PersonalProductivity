# Event-driven systems

Use events when the domain and integration style are naturally asynchronous.

## Events are facts

Prefer events that describe something that happened:

- OrderPlaced
- PaymentAuthorized
- InventoryReserved

Avoid using events as disguised commands unless the pattern is explicitly command messaging.

## Where event-driven systems fit well

- one action should trigger many downstream reactions
- consumers should evolve independently
- temporal decoupling is useful
- eventual consistency is acceptable
- auditability of facts is valuable

## Key design rules

- events should be immutable
- schemas should be versioned
- consumers must be idempotent
- retries and dead-letter behavior must be defined
- correlation and causation identifiers should be present

## Risks

- unclear ownership of event schemas
- duplicate processing
- hidden workflow complexity
- accidental reliance on delivery order

## Decision question

Use event-driven systems because the workflow is asynchronous and decoupled by nature, not because a message broker is available.
