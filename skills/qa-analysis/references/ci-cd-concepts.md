# CI/CD concepts

## When to load this reference

Load this file when the task involves automated quality gates, workflow design, release pipelines, pull-request checks, or feedback speed.

## What this skill looks for

- understanding of where different tests should run in the pipeline
- ability to interpret failures, artifacts, and reports
- discipline around fast feedback and signal quality
- awareness of branch, merge, and deployment workflow implications

## What the QA engineer does

- puts automated quality checks where they influence change cheaply
- helps teams catch defects before deployment
- turns test results into enforceable release or merge decisions

## How this skill should work

1. Map the delivery pipeline and identify decision points.
2. Place the smallest high-signal checks earliest.
3. Separate fast gating checks from heavier scheduled checks.
4. Ensure failures are diagnosable through logs, reports, and artifacts.
5. Continuously remove noisy or redundant steps.

## What good outputs look like

- pipeline test placement rationale
- quality gate design
- failure-triage guidance
- reporting expectations

## How to assess proficiency

- Strong: CI improves decision quality and change safety.
- Weak: pipelines are slow, noisy, and ignored.

## Common failure modes

- running expensive checks too early
- tolerating flaky gates that teams bypass
- treating green pipelines as proof of real coverage

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
