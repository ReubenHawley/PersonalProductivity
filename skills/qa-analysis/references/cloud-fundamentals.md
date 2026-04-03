# Cloud fundamentals

## When to load this reference

Load this file when the product is cloud-hosted and QA needs to reason about environments, identity, networking, managed services, or hosted runners.

## What this skill looks for

- basic understanding of environments, networking boundaries, identity, and service dependencies
- awareness of how cloud configuration changes product behavior
- comfort validating cloud-hosted deployments and test setups
- ability to explain environment-specific risk clearly

## What the QA engineer does

- helps QA operate effectively in modern hosted environments
- improves diagnosis of cloud-only failures
- supports realistic test strategy for distributed services and environments

## How this skill should work

1. Identify which cloud concepts materially affect quality behavior.
2. Check environment access, service dependency assumptions, and hosted execution constraints.
3. Validate that the test approach matches the real runtime shape of the product.
4. Highlight cloud-specific risk where it changes release confidence.

## What good outputs look like

- environment risk notes
- deployment validation checks
- cloud-specific QA considerations
- access or dependency checklist

## How to assess proficiency

- Strong: QA can reason about the environment instead of only the application UI.
- Weak: cloud behavior is invisible in the QA plan.

## Common failure modes

- assuming local behavior equals hosted behavior
- ignoring identity and networking constraints
- missing dependency readiness in shared environments

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
