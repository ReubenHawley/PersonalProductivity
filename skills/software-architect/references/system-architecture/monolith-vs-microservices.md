# Monolith vs microservices

This is usually a question about timing, not ideology.

## Start with a modular monolith when

- the team is small
- the domain is still evolving
- release cadence is manageable within one deployable unit
- operational maturity is limited
- most changes still cut across the same codebase

## Move toward microservices when

- domain boundaries are well understood
- multiple teams need independent release cadence
- selective scale is a real requirement
- deploy coupling blocks delivery
- fault isolation or data isolation is important enough to justify distribution

## Anti-patterns

Do not choose microservices because:

- "Netflix uses them"
- the org wants a modern architecture label
- the future might scale one day

Do not stay monolithic because:

- the current system is familiar
- boundaries have become too painful to ignore

## Extraction triggers

Create explicit triggers in an ADR, such as:

- one module changes more than twice as often as the rest of the system
- a domain needs a different storage or runtime model
- release coupling is causing missed delivery targets
- one workload needs independent scaling beyond the rest of the system

## Recommendation bias

Bias toward modular monolith first. Extract services when the evidence arrives.
