# Mermaid C4-Style Diagrams

Use this for system context, container, and component views when communicating software architecture in C4 style through Mermaid.

## When to Use

- Explaining a system to engineers or stakeholders
- Showing people, systems, containers, and components
- Mapping boundaries and responsibilities

## Important Constraint

Mermaid does not natively implement the full C4 model in the same way as dedicated C4 tooling. Use Mermaid flowchart constructs to represent C4 levels clearly and explicitly.

## Recommended Approach

- Use one diagram per C4 level.
- Label the diagram as context, container, or component.
- Use subgraphs to show boundaries.
- Keep relationships sentence-like and directional.

## Concrete Example

See `assets/examples/c4-container-online-store.mmd`.

## Explanation

This is a container-style C4 view. It shows major deployable parts and external dependencies without diving into classes or request sequencing.

## Gotchas

- Do not mix context, container, and component details in one diagram.
- Avoid pretending Mermaid has first-class C4 semantics if the renderer does not.
- Keep labels role-oriented: `Backend API`, not `backend-api-prod-west-eu`.
- If the user asks for strict C4 notation, say Mermaid is being used as an approximation.
