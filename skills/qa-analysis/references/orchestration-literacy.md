# Orchestration literacy

## When to load this reference

Load this file when the QA context includes Kubernetes or similar orchestration, preview environments, service scheduling, or deployment-topology debugging.

## What this skill looks for

- basic awareness of pods, services, configs, rollouts, and environment topology
- ability to reason about deployment differences between environments
- comfort validating whether a failure is code, config, or orchestration related
- understanding of where environment instability affects QA results

## What the QA engineer does

- helps QA understand how distributed test environments are actually running
- supports diagnosis of environment-specific failures
- improves release confidence in platform-heavy systems

## How this skill should work

1. Map the deployed components relevant to the test target.
2. Check routing, configuration, rollout state, and service dependencies.
3. Differentiate product defects from deployment or environment defects.
4. Feed environment findings back into release readiness or test stability decisions.

## What good outputs look like

- environment-topology notes
- deployment risk observations
- reproducibility guidance
- platform-related test caveats

## How to assess proficiency

- Strong: the engineer can explain where the app is running and why that matters.
- Weak: platform issues are treated as mysterious external blockers.

## Common failure modes

- testing without understanding environment topology
- misclassifying config errors as product defects
- ignoring rollout state during verification

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
