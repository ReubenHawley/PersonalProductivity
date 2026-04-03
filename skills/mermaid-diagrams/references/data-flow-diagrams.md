# Mermaid Data Flow Diagrams

Use this for how information moves between external actors, processes, stores, and systems.

## When to Use

- Explaining input, processing, storage, and output
- Showing data boundaries and transformations
- Describing system-level movement of information

## Recommended Approach

Mermaid does not have a dedicated DFD syntax. Use `flowchart` and apply DFD concepts explicitly:

- external entities as rectangles
- processes as named boxes
- data stores as database-like nodes or labeled boxes
- data flows as labeled arrows

## Concrete Example

See `assets/examples/dfd-order-processing.mmd`.

## Explanation

This diagram emphasizes the movement of data and transformation points rather than deployment topology or object structure.

## Gotchas

- DFDs are about flow, not infrastructure ownership.
- Label arrows with the data being moved, not vague verbs like `calls`.
- If every node is a service, you may actually need a logical architecture or sequence diagram.
- Avoid mixing control flow and data flow unless the distinction stays clear.
