# Scenario example: startup platform choosing system shape

## Context

A startup expects growth but does not know the true demand curve. One cross-functional team owns the full product. Release speed matters more than theoretical horizontal independence.

## Option A: microservices now

Pros:

- future service isolation
- selective scale potential

Cons:

- network complexity
- contract governance burden
- slower delivery for a small team
- higher operational overhead

## Option B: modular monolith now with extraction triggers

Pros:

- faster delivery
- simpler testing and deployment
- clearer path to learn boundaries before distributing

Cons:

- shared deployment unit
- some future extraction cost

## Recommendation

Choose the modular monolith. Record explicit extraction triggers and enforce module boundaries now.

## Review trigger

Revisit when a module becomes a release bottleneck, a scaling hotspot, or requires a distinct security boundary.
