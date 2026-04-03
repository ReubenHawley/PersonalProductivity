# Mermaid State Machines

Use this for lifecycle transitions, workflow states, and event-driven behavior of one entity or subsystem.

## When to Use

- Modeling lifecycle states
- Explaining allowed transitions
- Showing entry points, terminal states, and event triggers

## Syntax Pattern

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> Submitted : submit
    Submitted --> Approved : approve
    Submitted --> Rejected : reject
    Approved --> Archived : archive
    Rejected --> Draft : revise
```

## Concrete Example

See `assets/examples/state-machine-order-lifecycle.mmd`.

## Explanation

This captures the lifecycle of an order and makes allowed transitions explicit. That is clearer than describing the state model in prose.

## Gotchas

- A state machine should center on one entity or one coherent process.
- Do not model every background implementation detail as a state.
- If the focus is multi-party interaction over time, use a sequence diagram instead.
- Be careful not to confuse events with states. `payment_authorized` is an event, `Paid` is a state.
