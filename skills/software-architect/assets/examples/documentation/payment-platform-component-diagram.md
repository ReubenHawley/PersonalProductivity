# Example: payment service component diagram

## Purpose

This is a C4 component view for the Payment Service container.

```mermaid
flowchart LR
    Api[Payments API Controller] --> App[Payment Application Service]
    App --> Fraud[Fraud Policy Engine]
    App --> Repo[Payment Repository]
    App --> Publisher[Payment Event Publisher]
    Repo --> Db[(Payments Database)]
    Publisher --> Bus[(Event Bus)]
```

## Responsibilities

- Payments API Controller validates and translates HTTP requests
- Payment Application Service coordinates use cases
- Fraud Policy Engine evaluates payment risk rules
- Payment Repository persists payment state
- Payment Event Publisher emits facts such as PaymentAuthorized

## Why this level

Use this diagram when engineers need to understand internals of one service, not the entire platform.
