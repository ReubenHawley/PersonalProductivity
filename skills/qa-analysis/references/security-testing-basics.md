# Security testing basics

## When to load this reference

Load this file when the product has meaningful auth, data, session, input, or exposure risk and QA must identify common application-security failures.

## What this skill looks for

- awareness of common application-security risk categories
- testing of auth, authorization, session handling, input validation, and exposure paths
- security regression thinking for known risk areas
- ability to distinguish routine QA defects from security-impacting defects

## What the QA engineer does

- helps catch common security weaknesses before release
- supports secure-by-default behavior and vulnerability verification
- raises issues with appropriate risk framing

## How this skill should work

1. Identify the product assets and flows that require protection.
2. Map likely abuse paths, not only normal user paths.
3. Test authentication, authorization, input handling, and data exposure behaviors.
4. Treat security findings with evidence and risk context.
5. Recommend specialist escalation when the risk exceeds basic QA coverage.

## What good outputs look like

- security-focused test notes
- findings with impact framing
- regression checks for known vulnerabilities
- escalation notes where needed

## How to assess proficiency

- Strong: QA can spot common security weaknesses and frame them properly.
- Weak: security is reduced to “the scan passed.”

## Common failure modes

- ignoring authorization edge cases
- reporting security findings without impact context
- assuming tooling alone provides meaningful coverage

## How to use this reference in analysis

When this reference is loaded:

- describe why the skill matters in the current QA context
- separate foundational expectations from environment-specific expectations
- judge the skill using evidence, not title inflation or tool-name familiarity
- tie recommendations to product risk, release confidence, and delivery efficiency
- prefer concrete gaps and actions over generic praise
