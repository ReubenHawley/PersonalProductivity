# Mermaid Class Diagrams

Use this for domain models, object relationships, inheritance, interfaces, and key attributes or methods.

## When to Use

- Modeling classes and their relationships
- Showing inheritance or implementation
- Explaining a domain model at code-design level

## Syntax Pattern

```mermaid
classDiagram
    class Order {
        +string id
        +OrderStatus status
        +calculateTotal()
    }

    class Customer {
        +string customerId
        +string email
    }

    class PaymentService {
        +authorize(orderId)
    }

    Customer "1" --> "0..*" Order : places
    PaymentService ..> Order : processes
```

## Explanation

- Use `classDiagram` as the header.
- Define classes with attributes and methods only when they matter.
- Use relationships sparingly: association, dependency, inheritance, composition.
- Add multiplicity only where it helps the reader.

## Concrete Example

See `assets/examples/class-diagram-subscription-billing.mmd`.

This example shows a subscription billing domain without leaking implementation details like repositories, controllers, or ORM annotations.

## Gotchas

- Do not model every class in the codebase. Focus on the relevant slice.
- Avoid stuffing method signatures with full parameter types unless that precision is necessary.
- Mermaid class diagrams are not a full UML replacement. Keep notation simple.
- Too many relationships quickly become unreadable.
