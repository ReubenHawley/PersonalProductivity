# Design Systems and Tokens

Use this reference when the task needs visual consistency, component alignment, or reusable UI rules.

## Design-System Principles

- Define reusable decisions, not just reusable components.
- Start with typography, spacing, color, radius, elevation, and motion roles.
- Keep semantic token names aligned to intent, not raw values.

## Token Layers

- primitive tokens: raw values
- semantic tokens: purpose-based values
- component tokens: component-level mappings

## Implementation Guidance

- create or extend tokens before hard-coding values repeatedly
- keep token naming consistent across light/dark and state variants
- do not let components invent their own spacing or color systems ad hoc

## When to Invest

- repeated UI patterns across multiple screens
- visual inconsistency causing product drift
- multiple contributors shipping UI into the same surface

## Gotchas

- overbuilding a full design system for one small screen
- naming tokens after colors instead of meaning
- adding component variants with no real product need
