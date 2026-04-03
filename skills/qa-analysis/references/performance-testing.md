# Performance testing

## When to load this reference

Load this file when the task involves latency, throughput, capacity, load behavior, degradation, or performance risk over time.

## What this skill looks for

- realistic workload models instead of arbitrary request floods
- clear thresholds, service-level expectations, and measurement choices
- understanding of average versus percentile behavior
- ability to interpret results and identify bottlenecks

## What the QA engineer does

- tests whether the system remains usable and stable under expected and stressed conditions
- finds performance regressions before production impact
- supports capacity and scalability decisions

## How this skill should work

1. Define the business-critical workflows and target load profile.
2. Choose the right test type: smoke, load, stress, spike, or soak.
3. Set thresholds tied to user or service expectations.
4. Run tests in an environment whose limits are understood.
5. Interpret results using latency distributions, errors, and resource behavior.

## What good outputs look like

- load model
- thresholds
- performance results and interpretation
- bottleneck or risk summary

## How to assess proficiency

- Strong: performance work is hypothesis-driven and decision-oriented.
- Weak: tests generate numbers without a model or threshold.

## Common failure modes

- testing unrealistic traffic patterns
- reporting averages without percentiles
- treating a one-off run as enduring capacity proof

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
