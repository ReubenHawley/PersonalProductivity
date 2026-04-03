# Containerisation basics

## When to load this reference

Load this file when the task involves reproducible execution environments, test runners, service dependencies, or environment parity between local and CI runs.

## What this skill looks for

- understanding of images, containers, environment variables, and ports
- ability to run or package test dependencies consistently
- awareness of configuration drift between environments
- basic troubleshooting of containerized test runs

## What the QA engineer does

- helps QA run tests consistently across machines and pipelines
- reduces local-environment excuses by standardizing execution conditions
- supports stable integration testing with dependent services

## How this skill should work

1. Identify which parts of the test environment benefit from containerization.
2. Define repeatable runtime configuration for test execution and dependencies.
3. Check whether the containerized setup mirrors the behavior that matters.
4. Use containers to improve repeatability, not to hide unknown complexity.

## What good outputs look like

- containerized runner approach
- dependency startup guidance
- environment parity notes
- configuration checklist

## How to assess proficiency

- Strong: environments are reproducible and easy to reason about.
- Weak: containers are used but the team still cannot reproduce failures reliably.

## Common failure modes

- treating containerization as a substitute for understanding the environment
- opaque startup behavior
- unmanaged secrets or configuration drift

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
