# Mermaid Logical Architecture Diagrams

Use this for high-level module boundaries, layers, domains, or services without tying the picture to specific runtime infrastructure.

## When to Use

- Showing bounded contexts or modules
- Explaining layer separation
- Communicating ownership and dependencies

## Recommended Mermaid Form

Use `flowchart` with subgraphs for bounded areas and directional arrows for dependencies.

## Concrete Example

See `assets/examples/logical-architecture-layered-commerce.mmd`.

## Explanation

This is a logical architecture view because it focuses on conceptual responsibilities and dependencies rather than hosts, pods, or network paths.

## Gotchas

- Do not confuse logical architecture with deployment architecture.
- Avoid mixing implementation detail such as libraries or frameworks into this view.
- If time ordering matters, use a sequence diagram instead.
- If data cardinality matters, use an ERD instead.
