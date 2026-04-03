# Test design techniques

## When to load this reference

Load this file when the task requires evaluating how a QA engineer derives high-value test coverage from requirements, risk, rules, states, and edge conditions.

## What this skill looks for

- use of structured techniques instead of ad hoc guessing
- good selection of representative, boundary, negative, and state-based cases
- coverage that reflects business rules and failure modes
- efficient case selection rather than case explosion

## What the QA engineer does

- translates requirements and behaviors into meaningful test conditions
- uses methods such as boundary analysis, decision tables, equivalence partitions, and state transitions
- chooses a small number of high-signal cases over a large number of redundant ones

## How this skill should work

1. Model the system rule, workflow, or state behavior that needs testing.
2. Choose the technique that best fits the problem shape.
3. Derive test conditions, then select cases that maximize signal.
4. Include valid, invalid, and edge behaviors.
5. Check for missing combinations, transitions, or constraints.

## What good outputs look like

- test conditions
- case derivation rationale
- compact set of high-value test cases
- coverage notes for rules and boundaries

## How to assess proficiency

- Strong: the engineer can explain why each case exists.
- Weak: cases are repetitive, UI-only, or copied from happy-path acceptance criteria.

## Common failure modes

- confusing detailed scripts with thoughtful coverage
- ignoring invalid and boundary behavior
- overusing one technique for every problem

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
