# Example: order platform evolution

## Stage 1: modular monolith

Modules:

- Catalog
- Ordering
- Payments
- Fulfillment
- Notifications

Why this stage works:

- one product team
- moderate traffic
- frequent business rule changes
- low desire for distributed operational overhead

## Stage 2: introduce events inside the monolith boundary

Events:

- OrderPlaced
- PaymentCaptured
- ShipmentCreated

Why:

- decouple notifications and analytics
- build habits around event contracts
- reduce direct coupling between modules

## Stage 3: extract payments service

Reason:

- external gateway logic changes rapidly
- security boundary and audit requirements increase
- payments needs independent deploy cadence

## Stage 4: evaluate fulfillment extraction

Do not extract by default. Extract only if warehouse logic, integrations, or scaling justify it.

## Lesson

The architecture evolves by pressure, not by fashion.
