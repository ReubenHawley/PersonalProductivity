# Mermaid ERD

Use this for data entities, keys, attributes, and cardinality in a database-oriented view.

## When to Use

- Relational data modeling
- Explaining tables and relationships
- Showing cardinality and key fields

## Syntax Pattern

```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : places
    ORDER ||--|{ ORDER_ITEM : contains
    PRODUCT ||--o{ ORDER_ITEM : appears_in

    CUSTOMER {
        uuid id PK
        string email
        datetime created_at
    }

    ORDER {
        uuid id PK
        uuid customer_id FK
        string status
    }
```

## Explanation

- Use `erDiagram` as the header.
- Write relationships first or last, but stay consistent.
- Include only the fields that matter to the question.
- Mark keys when helpful with `PK` and `FK`.

## Concrete Example

See `assets/examples/erd-project-task-tracking.mmd`.

This example shows ownership and assignment separately so the reader can see that project ownership and task assignment are distinct relationships.

## Gotchas

- ERD is for data shape, not service interactions or business workflow.
- Overloading entities with every column hurts readability.
- Mermaid ERD syntax is simpler than dedicated modeling tools, so avoid over-precise notation.
- Be careful with many-to-many relationships. Sometimes an explicit join entity is clearer.
