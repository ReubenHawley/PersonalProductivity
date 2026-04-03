---
name: qa-testing
description: Unified QA testing skill for test strategy, Playwright web testing, NUnit C# testing, mobile test planning, and Android UI automation. Use when defining what to test, building or fixing automated tests, designing test suites, setting quality gates, or stabilizing test execution across web, .NET, and mobile stacks.
---

# QA Testing

This is the single entry point for `qa-testing-*` work.

Use this skill when the problem is about how to design, structure, run, stabilize, or scale automated testing. Stay in this skill and load only the references and assets needed for the test layer, platform, and framework involved.

Do not treat strategy, Playwright, NUnit, mobile, and Android as separate skills anymore. Treat them as testing domains under one parent skill.

## Why This Skill Exists

Testing work is fragmented when strategy, framework-specific implementation, and flake control are split into separate entry points. This skill exists to connect them:

- strategy should drive where tests live
- framework guidance should fit the chosen layer
- platform specifics should only load when needed
- CI economics and diagnosability should be part of test design, not cleanup work

## When to Use

Use this skill when the user needs:

- a risk-based test strategy or release gate model
- Playwright E2E design, debugging, or CI setup
- NUnit fixture design or C# integration/API test structure
- mobile test strategy across Android and cross-platform surfaces
- Android UI automation with Espresso, Compose Testing, or UIAutomator
- help reducing flake, improving determinism, or choosing the right test layer

## How to Use This Skill

1. Clarify the product area, platform, and failure risk.
2. Decide whether the task is mainly:
   - testing strategy
   - web E2E with Playwright
   - .NET test architecture with NUnit
   - mobile test strategy
   - Android test implementation
3. Load the smallest relevant reference set.
4. Use the matching assets/templates only after the approach is clear.
5. Keep heavy suites thin and diagnostically rich.

## Core Testing Principles

- Use the smallest effective layer first.
- Tests should prove behavior, not mirror implementation.
- Failures must be diagnosable with artifacts and evidence.
- Retries are a signal, not a cure.
- Shared mutable state is an anti-pattern by default.
- A suite that passes only on rerun is not healthy.
- CI budget matters; protect the mainline first, then expand depth on schedule.

## Domain Routing

### Test Strategy

Load when the user needs risk-based planning, release gates, quality signals, or layer selection.

References:

- `references/strategy/operational-playbook.md`
- `references/strategy/comprehensive-testing-guide.md`
- `references/strategy/shift-left-testing.md`
- `references/strategy/test-automation-patterns.md`
- `references/strategy/contract-testing-2026.md`
- `references/strategy/observability-driven-testing.md`
- `references/strategy/quality-metrics-dashboard.md`
- `references/strategy/feature-matrix-vs-test-matrix-gate.md`

Assets:

- `assets/strategy/test-strategy-template.md`
- `assets/strategy/template-test-case-design.md`
- `assets/strategy/runbooks/template-flaky-test-triage-deflake-runbook.md`
- `assets/strategy/runbooks/template-release-coverage-audit.md`

Data:

- `data/strategy/sources.json`

### Playwright Web Testing

Load when the task is web E2E authoring, flake diagnosis, authentication flows, visual regression, or Playwright CI.

References:

- `references/playwright/playwright-patterns.md`
- `references/playwright/playwright-authentication.md`
- `references/playwright/playwright-ci.md`
- `references/playwright/playwright-preflight-sandbox.md`
- `references/playwright/api-testing-playwright.md`
- `references/playwright/visual-regression-testing.md`
- `references/playwright/playwright-mcp.md`

Assets:

- `assets/playwright/template-playwright-e2e-review-checklist.md`
- `assets/playwright/template-playwright-fail-on-flaky-reporter.js`
- `assets/playwright/template-playwright-preflight-checklist.md`

Data:

- `data/playwright/sources.json`

### NUnit for C#

Load when the task is fixture architecture, API/component/integration test structure, WireMock/Testcontainers, or .NET CI-safe test hardening.

References:

- `references/nunit/nunit-structure.md`
- `references/nunit/fixture-pattern.md`
- `references/nunit/testing-templates.md`
- `references/nunit/api-testing-nunit.md`
- `references/nunit/component-testing-nunit.md`
- `references/nunit/dependency-strategy-matrix.md`
- `references/nunit/wiremock-setup.md`
- `references/nunit/testcontainers-setup.md`
- `references/nunit/async-eventual-assertions.md`
- `references/nunit/anti-flakiness.md`
- `references/nunit/ci-parallelism-sharding.md`
- `references/nunit/infrastructure-troubleshooting.md`

Assets:

- `assets/nunit/nunit-handler-fixture-template.cs`
- `assets/nunit/nunit-handler-tests-template.cs`
- `assets/nunit/nunit-api-fixture-template.cs`
- `assets/nunit/nunit-api-tests-template.cs`
- `assets/nunit/nunit-api-request-builder-template.cs`
- `assets/nunit/nunit-api-test-case-sources-template.cs`
- `assets/nunit/nunit-wiremock-template.cs`
- `assets/nunit/nunit-database-launcher-template.cs`

Data:

- `data/nunit/data.json`

### Mobile Testing

Load when the task is cross-platform mobile QA strategy, device matrix planning, mobile release gates, or framework selection.

References:

- `references/mobile/framework-comparison.md`
- `references/mobile/flake-management.md`
- `references/mobile/device-farm-strategies.md`
- `references/mobile/mobile-performance-testing.md`
- `references/mobile/cross-platform-test-patterns.md`

Assets:

- `assets/mobile/device-matrix.md`
- `assets/mobile/mobile-test-plan.md`
- `assets/mobile/release-readiness-checklist.md`

Data:

- `data/mobile/sources.json`

### Android Testing

Load when the task is Android UI automation, Compose/Espresso implementation, Gradle Managed Devices, or Android CI stability.

References:

- `references/android/espresso-patterns.md`
- `references/android/compose-testing.md`
- `references/android/uiautomator.md`
- `references/android/gradle-managed-devices.md`
- `references/android/test-orchestrator-patterns.md`
- `references/android/screenshot-testing.md`
- `references/android/android-ci-optimization.md`

Assets:

- `assets/android/template-android-test-checklist.md`

Data:

- `data/android/sources.json`

## Default Output Shapes

Choose the smallest useful output for the request:

- testing strategy and quality gates
- framework-specific implementation plan
- flake diagnosis and remediation plan
- test fixture or suite structure
- CI execution guidance
- release-readiness audit

## Interpretation Rules

- "More tests" is not automatically better; coverage should follow risk.
- "Stable test suite" means reproducible failures and deterministic setup, not more retries.
- "Comprehensive" does not mean every behavior at the E2E layer.
- "CI-ready" means economically runnable, observable, and actionable on failure.
