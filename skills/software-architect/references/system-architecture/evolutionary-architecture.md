# Evolutionary architecture

A good system architecture includes a path for change.

## Evolution path example

1. Start with a layered or modular monolith
2. Separate modules by domain and data ownership
3. Define internal contracts clearly
4. Add asynchronous events at module boundaries where decoupling helps
5. Extract services only where independence has a proven payoff

## Useful review triggers

- deploy lead time worsens
- one domain becomes a scaling hotspot
- on-call noise clusters around a single bounded area
- security or compliance requires stronger data isolation
- multiple teams contend on the same module boundary

## Design for extraction without overengineering

Good signs:

- stable interfaces
- clear module ownership
- limited shared database coupling

Bad signs:

- a distributed system with no clear domain ownership
- abstractions added only because extraction might happen one day
