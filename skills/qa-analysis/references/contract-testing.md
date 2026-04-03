# Contract testing

## When to load this reference

Load this file when the environment has service boundaries, independently deployed systems, or API compatibility risk between producers and consumers.

## What this skill looks for

- clear understanding of provider-consumer agreements
- coverage of required fields, formats, and behavioral expectations
- versioning and compatibility discipline
- CI verification of contract compliance

## What the QA engineer does

- prevents integration breakage caused by incompatible API changes
- makes expectations executable at service boundaries
- supports safer independent delivery in distributed systems

## How this skill should work

1. Identify the consumer expectations that must remain stable.
2. Capture those expectations as executable contracts.
3. Verify contracts on the provider side in CI.
4. Use failures to catch breaking changes before release.

## What good outputs look like

- consumer expectations
- provider verification checks
- compatibility rules
- boundary-risk assessment

## How to assess proficiency

- Strong: contract tests reduce cross-team release friction.
- Weak: teams rely on hope, manual coordination, or late integration testing.

## Common failure modes

- treating contract tests as a substitute for broader integration confidence
- capturing implementation detail instead of genuine interface expectations
- ignoring change-management discipline

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
