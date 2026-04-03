# SQL and database literacy

## When to load this reference

Load this file when the task requires validating persistence, diagnosing data defects, checking migrations, or proving state changes across systems.

## What this skill looks for

- ability to query core tables and interpret relational state
- understanding of joins, filters, aggregates, and transaction side effects
- comfort validating migrations, stored values, and data integrity
- ability to connect product behavior to backend data

## What the QA engineer does

- validates that application behavior is reflected correctly in the database
- helps diagnose defects that are invisible at the UI layer
- checks data integrity before and after changes

## How this skill should work

1. Identify which records or states should change as a result of the workflow.
2. Query the database to validate preconditions and postconditions.
3. Check for orphaned, duplicate, missing, or malformed data.
4. Use database evidence to support defect reporting or fix validation.

## What good outputs look like

- validation queries
- data integrity findings
- migration verification notes
- defect evidence from database state

## How to assess proficiency

- Strong: the engineer can verify business outcomes through data, not just screens.
- Weak: backend data is treated as a black box.

## Common failure modes

- unsafe direct data edits in shared environments
- querying without understanding state relationships
- validating only one table when the workflow spans several

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
