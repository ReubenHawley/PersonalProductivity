# API testing

## When to load this reference

Load this file when the task involves service validation, endpoint behavior, integration rules, contracts, auth, schemas, or error handling.

## What this skill looks for

- coverage of happy path, negative path, auth, schema, and edge behavior
- understanding of HTTP semantics, payloads, idempotency, and state changes
- use of assertions that validate outcomes, not just status codes
- attention to integration boundaries and side effects

## What the QA engineer does

- tests service behavior below the UI layer
- finds defects earlier and more deterministically than end-to-end UI-only strategies
- validates business rules, data contracts, and failure responses

## How this skill should work

1. Understand the endpoint contract, state model, and dependencies.
2. Design positive, negative, boundary, authorization, and error-path checks.
3. Assert on payload content, side effects, and data integrity.
4. Use service-level tests to protect critical workflows before UI layers.

## What good outputs look like

- API test collections or suites
- request and response assertions
- schema or contract checks
- integration risk notes

## How to assess proficiency

- Strong: the engineer reasons about service behavior, not just endpoints in isolation.
- Weak: testing stops at status code 200 checks.

## Common failure modes

- ignoring state setup and teardown
- omitting negative and auth cases
- testing through the UI when API coverage would be faster and clearer

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
