# REST design

REST works best when the system exposes resources and the consumers benefit from broad compatibility and simple tooling.

## Good REST practices

- model stable resources
- use nouns in paths, not verbs
- use HTTP methods intentionally
- return clear status codes
- use problem details or another consistent error envelope
- support idempotency for retried unsafe operations when needed
- paginate collections
- validate input and return actionable errors

## Example shapes

- `GET /orders/{id}`
- `POST /orders`
- `PATCH /orders/{id}/shipping-address`
- `GET /users/{id}/orders`

## Common mistakes

- RPC disguised as REST
- inconsistent error bodies
- under-specified partial updates
- hidden breaking changes
- no idempotency for payment or create flows

## When REST is the right default

- public APIs
- frontend to backend communication
- CRUD-heavy workflows
- cases where manual debugging and tooling simplicity matter
