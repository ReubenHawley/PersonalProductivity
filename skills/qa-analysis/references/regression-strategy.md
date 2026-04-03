# Regression strategy

## When to load this reference

Load this file when the task concerns preventing quality drift as the product changes or deciding what must be rechecked after fixes, releases, or refactors.

## What this skill looks for

- a clear distinction between smoke checks, targeted regression, and full regression
- risk-based selection of what needs repeated protection
- a sustainable automation boundary
- feedback speed and flakiness control

## What the QA engineer does

- protects critical workflows from breakage as code changes
- turns escaped defects and recurring failures into regression assets
- keeps regression scope bounded so the suite remains useful

## How this skill should work

1. Identify which user journeys and system contracts must remain stable.
2. Classify checks by cost, signal, and execution frequency.
3. Decide which protections belong on pull requests, merges, nightly runs, or release candidates.
4. Continuously retire redundant checks and fix or quarantine flaky ones.
5. Use defect history and incident learning to evolve regression coverage.

## What good outputs look like

- regression scope definition
- suite layering by execution stage
- automation candidate list
- maintenance rules for flaky or stale tests

## How to assess proficiency

- Strong: regression is selective, stable, and tied to real product risk.
- Weak: regression means “run everything again” with no discipline.

## Common failure modes

- letting suites grow without pruning
- protecting low-value paths while critical paths remain weak
- treating flaky tests as normal noise

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
