# C4 model

The C4 model gives a clean hierarchy for architecture diagrams.

## Level 1: system context

Shows the system, its users, and neighboring systems.

Use when:

- introducing the system
- aligning on boundaries
- explaining external dependencies

## Level 2: container

Shows major deployable or runnable building blocks and how they interact.

Use when:

- describing runtime structure
- preparing platform or operations conversations
- clarifying data flows between major parts

## Level 3: component

Shows significant internal parts within a container.

Use when:

- explaining one service or application in implementation-facing detail
- discussing responsibilities and collaboration inside a boundary

## Level 4: code

Use sparingly. Most architecture work does not need this.

## Rule

Choose the lowest level that answers the audience's question. No lower.
