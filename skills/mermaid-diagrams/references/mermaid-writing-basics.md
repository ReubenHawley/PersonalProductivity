# Mermaid Writing Basics

Use this reference for Mermaid-wide rules before loading a specific diagram type.

## Baseline Pattern

1. Pick one Mermaid diagram type.
2. Declare it on the first line, such as `flowchart TD` or `sequenceDiagram`.
3. Use stable identifiers where Mermaid expects them.
4. Keep labels human-readable.
5. Add styling only when it improves understanding.

## Naming Guidance

- Identifiers should be short and ASCII-safe.
- Labels can be more descriptive than identifiers.
- Reuse the same identifier for the same concept throughout one diagram.
- Avoid punctuation-heavy identifiers. Use `order_service`, not `order-service/v2`.

## Readability Guidance

- Prefer 5 to 12 nodes per diagram when possible.
- Split large diagrams into multiple views.
- Keep edge labels short.
- Group related nodes with subgraphs only when the grouping is meaningful.

## Escaping and Syntax Risks

- Quotes and brackets can get messy quickly. Keep labels simple unless the syntax requires more.
- HTML-like formatting support varies by Mermaid renderer. Do not rely on it unless necessary.
- Very long labels often make diagrams unreadable even when syntactically valid.
- Some Mermaid renderers lag behind the latest syntax. Favor common, boring constructs.

## Validation Checklist

- Does the chosen diagram type match the communication goal?
- Are node names clear without reading a paragraph of explanation?
- Could two people interpret the same arrow differently?
- Are there too many concerns in one picture?
- Would splitting into two diagrams improve clarity?

## Common Gotchas

- Mixing syntax from different Mermaid diagram types in one block
- Using over-detailed labels that wrap badly
- Encoding every implementation detail instead of the decision-relevant structure
- Relying on renderer-specific features without checking support
