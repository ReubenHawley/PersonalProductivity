# Event-driven contracts

Event contracts define facts that other systems can react to asynchronously.

## Event contract rules

- event names should describe facts
- event payloads should be explicit and versioned
- include event id, occurred-at time, producer, correlation id, and causation id where useful
- consumers must be idempotent
- retries and dead-letter behavior must be defined
- treat order guarantees as explicit, never assumed

## Event contract skeleton

- event name
- schema version
- producer
- delivery semantics
- fields
- compatibility notes
- examples
- consumer obligations

## Common mistakes

- sending commands as facts
- changing schemas without compatibility rules
- omitting metadata needed for tracing
- assuming exactly-once delivery
