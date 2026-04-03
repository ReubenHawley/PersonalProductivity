# Test data management

## When to load this reference

Load this file when the task depends on reliable data setup, environment repeatability, privacy-safe data use, or deterministic automation.

## What this skill looks for

- repeatable setup and reset strategies
- clear ownership of seed data, fixtures, and environment state
- protection against data collisions and stale records
- privacy and masking awareness where production-like data is used

## What the QA engineer does

- ensures tests start from known states
- reduces false failures caused by dirty or inconsistent environments
- supports scalable automation and CI repeatability

## How this skill should work

1. Map the data entities and states needed for testing.
2. Choose a strategy: synthetic data, seeded data, masked copies, or generated fixtures.
3. Define reset, cleanup, and uniqueness rules.
4. Ensure sensitive data handling is compliant with the environment.

## What good outputs look like

- data setup strategy
- fixtures or seed patterns
- cleanup/reset rules
- data-risk notes

## How to assess proficiency

- Strong: tests are reproducible because data is controlled.
- Weak: failures are blamed on “bad environment” without a discipline for fixing it.

## Common failure modes

- shared mutable data with no reset model
- hard-coded accounts that become fragile
- unsafe use of sensitive data

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
