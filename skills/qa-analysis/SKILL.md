---
name: qa-analysis
description: Analyze QA engineering roles, capability gaps, hiring rubrics, and team practices. Use when defining QA scope, assessing QA maturity, or mapping hard-skill expectations.
---

# qa-analysis

## Purpose

Use this Skill to analyze the QA Engineer domain, define what QA is responsible for, and evaluate the hard-skill expectations needed for effective QA work.

This Skill is designed for role design, capability mapping, interview rubric creation, team maturity reviews, learning plans, and QA process audits.

## What this Skill covers

This Skill treats QA as a risk-reduction and confidence-building discipline across the software delivery lifecycle. It covers:

- what QA owns and influences
- what QA engineers look for in products and delivery systems
- what QA engineers do day to day
- which hard skills matter, when they matter, and how to judge them
- how to turn QA expectations into clear outputs such as role definitions, matrices, or gap analyses

Use ISTQB-style testing concepts for testing craft, ISO/IEC 25010-style quality attributes for product quality thinking, OWASP-style security thinking for application risk, and WCAG-style accessibility expectations for inclusive product behavior when relevant.

## When to use this Skill

Use this Skill when the task involves any of the following:

- defining the scope of QA or quality engineering
- comparing manual QA, QA engineering, automation QA, SDET, performance QA, or security-oriented QA work
- building a QA competency matrix or hiring rubric
- assessing a team, candidate, or organization against QA hard-skill expectations
- designing a learning path for a QA engineer
- evaluating whether a release process has enough quality coverage

## When not to use this Skill

Do not use this Skill as the primary framework for pure software development tasks, product management tasks, or compliance-only legal interpretation. It can support those tasks, but its center of gravity is QA capability analysis.

## Operating stance

Treat QA as both product verification and defect prevention.

A strong QA analysis should always answer four questions:

1. What risks matter most?
2. What evidence would reduce uncertainty?
3. Which QA skills are required to produce that evidence?
4. Which gaps would materially reduce release confidence or product quality?

## Progressive discovery rules

Do not load every reference file by default.

Start with this file only. Then load only the reference files that match the task. For example:

- For role-definition tasks, start with `test-planning.md`, `requirements-and-systems-thinking.md`, `defect-reporting-and-triage.md`, `sdlc-and-agile-delivery.md`, and then add automation or platform skills only if the role requires them.
- For automation-focused roles, add `programming-fundamentals.md`, `ui-automation-design.md`, `api-testing.md`, `ci-cd-concepts.md`, and `test-data-management.md`.
- For platform-heavy environments, add `containerisation-basics.md`, `orchestration-literacy.md`, `cloud-fundamentals.md`, and `observability-and-log-analysis.md`.
- For specialist expectations, add `performance-testing.md`, `security-testing-basics.md`, or `accessibility-testing.md`.

Only load multiple reference files when the task genuinely spans multiple QA capability areas.

## Default workflow

1. Define the target context.
   Identify the product type, delivery model, release cadence, risk profile, and whether the task is about a person, role, team, or process.

2. Define the QA domain.
   Clarify whether the ask is centered on functional quality, regression protection, automation, API/service quality, platform reliability, performance, security, accessibility, or release governance.

3. Select the minimum relevant hard-skill references.
   Load only the reference files needed for the task.

4. Evaluate current-state evidence.
   Look for actual QA behaviors, not labels. Prefer evidence such as test assets, CI checks, defect quality, risk framing, observability usage, and release criteria over claims of experience.

5. Identify risk-bearing gaps.
   Separate cosmetic weaknesses from gaps that materially increase defect escape risk, flakiness, release uncertainty, or delivery drag.

6. Recommend action.
   Produce a clear priority order: foundational fixes first, then leverage improvements, then specializations.

7. Deliver a concrete output.
   Tailor the response into one of these patterns:
   - QA domain definition
   - role description
   - hard-skill matrix
   - candidate or team assessment
   - maturity review
   - learning roadmap
   - interview rubric

## Output requirements

Every strong answer produced with this Skill should explicitly cover:

- the QA scope being analyzed
- what the QA function is expected to look for
- what activities the QA function performs
- which hard skills are required
- which skills are foundational versus situational
- the biggest gaps, tradeoffs, or risks
- the most practical next actions

## Hard-skill reference map

Load the following files only as needed:

- [Test planning](references/test-planning.md)
- [Test design techniques](references/test-design-techniques.md)
- [Regression strategy](references/regression-strategy.md)
- [Defect reporting and triage](references/defect-reporting-and-triage.md)
- [SDLC and Agile delivery](references/sdlc-and-agile-delivery.md)
- [Programming fundamentals](references/programming-fundamentals.md)
- [UI automation design](references/ui-automation-design.md)
- [API testing](references/api-testing.md)
- [Contract testing](references/contract-testing.md)
- [Test data management](references/test-data-management.md)
- [SQL and database literacy](references/sql-and-database-literacy.md)
- [CI/CD concepts](references/ci-cd-concepts.md)
- [Containerisation basics](references/containerisation-basics.md)
- [Orchestration literacy](references/orchestration-literacy.md)
- [Cloud fundamentals](references/cloud-fundamentals.md)
- [Performance testing](references/performance-testing.md)
- [Security testing basics](references/security-testing-basics.md)
- [Observability and log analysis](references/observability-and-log-analysis.md)
- [Accessibility testing](references/accessibility-testing.md)
- [Requirements and systems thinking](references/requirements-and-systems-thinking.md)

## How to reason about proficiency

Use three simple levels unless the task asks for something else:

- Foundational: can execute with guidance and understands why the skill matters
- Independent: can own the work end to end in normal conditions
- Advanced: can set strategy, improve systems, teach others, and reduce risk at scale

Judge proficiency using evidence of decision quality, output quality, and repeatability — not only tool familiarity.

## Quality bar

A high-quality QA analysis:

- frames quality as risk and evidence, not just bug counting
- distinguishes product risk from process noise
- separates manual exploration value from automation value
- avoids treating tooling as competence in itself
- ties recommendations to release confidence, change safety, and user impact
- recognizes that some hard skills are universal while others depend on architecture and domain

## Common failure modes to avoid

Avoid these mistakes:

- describing QA as only “testing” or only “finding bugs”
- recommending end-to-end automation for everything
- ignoring API, data, CI, or observability layers in modern systems
- confusing flakiness volume with coverage quality
- treating accessibility or security as optional when the product risk profile clearly requires them
- using vague labels like “good communicator” without showing the QA behaviors that make communication effective

## Example requests this Skill should handle well

- Define the domain of QA engineering for a fintech company.
- Build a hard-skill matrix for a mid-level QA Engineer.
- Assess whether this candidate is stronger in manual QA, automation QA, or SDET work.
- Compare the skills needed for QA in a startup versus a regulated enterprise.
- Create an interview rubric for a QA Engineer focused on APIs and CI/CD.
- Identify the most important QA skill gaps in this team.
