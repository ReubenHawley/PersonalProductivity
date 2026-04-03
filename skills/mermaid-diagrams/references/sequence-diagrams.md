# Mermaid Sequence Diagrams

Use this for ordered interactions between users, services, queues, and external systems.

## When to Use

- Showing request-response flow
- Explaining orchestration across systems
- Describing success and failure paths over time

## Syntax Pattern

```mermaid
sequenceDiagram
    actor User
    participant Web as Web App
    participant API as Backend API
    participant DB as Orders DB

    User->>Web: Submit order
    Web->>API: POST /orders
    API->>DB: Insert order
    DB-->>API: Order persisted
    API-->>Web: 201 Created
    Web-->>User: Confirmation shown
```

## Concrete Example

See `assets/examples/sequence-checkout-payment-flow.mmd`.

## Explanation

This captures time order, branching, and external dependencies. That makes it better than a flowchart when interaction sequence matters.

## Gotchas

- Do not use sequence diagrams for static structure.
- Too many participants make the diagram hard to scan.
- Deeply nested `alt` and `loop` blocks become unreadable quickly.
- Keep message names concise and human-readable.
