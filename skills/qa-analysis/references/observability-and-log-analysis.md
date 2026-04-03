# Observability and log analysis

## When to load this reference

Load this file when the task involves diagnosing distributed failures, validating telemetry, or using logs, traces, and metrics as QA evidence.

## What this skill looks for

- ability to correlate test failures with logs, traces, and metrics
- understanding of what telemetry should exist for critical workflows
- use of observability to support triage and root-cause narrowing
- awareness of gaps where failures are not diagnosable

## What the QA engineer does

- turns opaque failures into diagnosable events
- helps QA validate not only product behavior but also operational visibility
- feeds incident learnings back into test strategy

## How this skill should work

1. Identify which signals matter for the workflow under test.
2. Use logs, traces, and metrics to confirm what happened and where.
3. Check whether the telemetry quality is good enough to support triage.
4. Highlight observability blind spots that reduce release confidence.

## What good outputs look like

- failure-correlation notes
- telemetry evidence
- observability gaps
- diagnostic recommendations

## How to assess proficiency

- Strong: the engineer can narrow failure causes quickly with telemetry.
- Weak: diagnosis stops at “test failed” with no deeper evidence.

## Common failure modes

- ignoring logs and traces in complex systems
- missing correlation identifiers or context
- assuming monitoring exists but never verifying it

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
