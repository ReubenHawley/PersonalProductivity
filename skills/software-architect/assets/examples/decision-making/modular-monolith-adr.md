# Choose a modular monolith for the first 12 months

## Status

Accepted

## Context

The product is early, the domain is still changing, and one team owns the system. The main risk is delivery friction, not independent scaling.

## Decision

Build as a modular monolith with explicit domain modules and an internal event model for decoupled reactions.

## Options considered

### Modular monolith

Chosen because it maximizes delivery speed while keeping architectural discipline.

### Microservices

Rejected for now because the complexity cost is too high for one team and current demand uncertainty.

## Consequences

We accept a shared deployment unit in exchange for faster iteration. We must enforce module boundaries and create extraction triggers.

## Assumptions

- one or two teams for the next year
- moderate traffic
- no immediate compliance-driven isolation need

## Risks

- modules could become tightly coupled if discipline is weak
- later extraction may require data separation work

## Review trigger

Revisit when payments, search, or fulfillment need independent release cadence or scaling.
