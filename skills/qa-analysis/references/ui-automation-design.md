# UI automation design

## When to load this reference

Load this file when the task concerns browser or app UI automation, cross-browser coverage, flaky tests, or end-to-end user flow protection.

## What this skill looks for

- stable selector strategy and synchronization discipline
- good decisions about what belongs in UI tests versus lower layers
- flakiness reduction patterns
- parallelization, reporting, and maintainable abstractions

## What the QA engineer does

- automates high-value user-visible workflows
- keeps tests resilient to timing and presentation noise
- uses page or component abstractions without obscuring intent
- supports cross-browser or device coverage where needed

## How this skill should work

1. Choose only workflows that justify UI-level cost.
2. Use robust selectors and deterministic waits.
3. Keep assertions close to meaningful user outcomes.
4. Minimize environmental dependence and random data instability.
5. Track and remove sources of flakiness aggressively.

## What good outputs look like

- stable UI test suites
- selector and abstraction conventions
- flakiness controls
- cross-browser execution plan

## How to assess proficiency

- Strong: UI suites are limited, purposeful, and reliable.
- Weak: UI tests duplicate API checks and fail intermittently.

## Common failure modes

- over-automating the UI layer
- brittle selectors tied to styling rather than behavior
- sleep-based synchronization

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
