---
name: software-dotnet-frontend
description: Design and implement production-ready, accessible frontend experiences in C#, Blazor, and .NET MAUI. Use when the task asks for a landing page, app UI, dashboard, workflow surface, prototype, UX audit, design system direction, or frontend visual refactor that should stay in .NET-native UI patterns.
---

# Software .NET Frontend

This skill is the single entry point for frontend UI, UX, and production frontend engineering work in Blazor and .NET MAUI.

Use it when the problem is not just "write UI code" but "shape and ship the interface well": composition, hierarchy, accessibility, interaction states, design systems, performance, testing, release discipline, and platform-specific implementation choices.

Do not treat design and implementation as separate skills here. Start from the user experience problem, then load only the references needed for the design and the target platform.

When implementing Blazor UI, prefer the code-behind pattern with co-located `.razor`, `.razor.cs`, and `.razor.css` files so markup, behavior, and styling stay separated but discoverable.

## Why This Skill Exists

Frontend work fails when visual design, interaction design, accessibility, and implementation are treated as separate passes. This skill exists to keep them connected:

- design intent should survive implementation
- implementation should respect platform-native strengths
- accessibility and state behavior should be part of the design, not cleanup work
- production readiness should be built into the frontend workflow, not bolted on after the UI looks done
- Blazor and .NET MAUI need different implementation guidance even when the design principles are shared

## When to Use

Use this skill when the user needs:

- a new landing page, app surface, dashboard, workflow, or settings UI
- a visual redesign or UX cleanup
- heuristic review, accessibility review, or CRO-oriented audit
- design-system or token guidance
- interaction and state design for Blazor or .NET MAUI
- frontend performance, testing, release readiness, or state-flow guidance for Blazor or MAUI
- help turning UI intent into Blazor or MAUI structure

## How to Use This Skill

1. Clarify the product goal, audience, and primary journey.
2. Decide whether the task is mainly:
   - visual direction
   - UX structure and flows
   - audit and remediation
   - design-system and token work
   - production hardening
   - Blazor implementation
   - .NET MAUI implementation
3. Load the smallest relevant shared reference set first.
4. Load exactly one platform implementation reference unless the task truly spans both Blazor and MAUI.
5. Produce the smallest artifact that moves the work forward: spec, audit, component direction, or implementation.

## Shared Design Foundations

Load these when the task needs concepts, principles, or design considerations before platform code decisions:

- `references/foundations/design-principles.md`
- `references/foundations/accessibility-and-state-design.md`
- `references/foundations/design-systems-and-tokens.md`

## Workflows

Load these when the user needs a repeatable process or a specific kind of design output:

- `references/workflows/ui-generation-workflow.md`
- `references/workflows/audit-and-review-workflow.md`
- `references/workflows/simplification-and-cro.md`

## Production Engineering

Load these when the task needs the production-ready frontend concepts that also matter in .NET-only projects:

- `references/production/operational-discipline.md`
- `references/production/performance-and-responsiveness.md`
- `references/production/state-and-data-flow.md`
- `references/production/testing-and-release-gates.md`

## Platform Implementations

Load only the platform reference that matches the target implementation:

- Blazor:
  `references/implementations/blazor-implementation.md`
- .NET MAUI:
  `references/implementations/maui-implementation.md`

## Core Principles

- Start with composition, not components.
- Give each screen or section one dominant job.
- Make hierarchy obvious in the first scan.
- Design for loading, empty, error, degraded, and success states.
- Treat performance, testing, and release readiness as frontend concerns, not downstream concerns.
- For Blazor pages and components, prefer code-behind with co-located `.razor`, `.razor.cs`, and `.razor.css` files over large single-file components.
- Prefer platform-native interaction patterns over visual novelty that fights the framework.
- Use motion to clarify hierarchy and feedback, not to decorate.
- Accessibility is a baseline requirement, not a QA afterthought.
- Design tokens should carry visual consistency; implementation files should consume them, not reinvent them.

## Design Interpretation Rules

- "Modern" does not mean dense, glossy, or animated by default.
- "Clean" means low ambiguity, strong hierarchy, and restrained visual noise.
- "Premium" means deliberate composition and typography, not more effects.
- "Simple" means reduced cognitive load, not reduced capability.

## Default Output Shapes

Choose the smallest useful output:

- visual thesis + content plan + interaction thesis
- design brief + state matrix + acceptance criteria
- UX audit with prioritized fixes
- design-system guidance and token direction
- production hardening checklist and implementation guidance
- Blazor implementation structure
- .NET MAUI implementation structure

## Assets

- `assets/design-brief.md`
- `assets/ux-review-checklist.md`
- `assets/audits/cro-audit-template.md`
- `assets/audits/simplification-audit-template.md`
- `assets/accessibility/template-wcag-testing.md`
- `assets/design-systems/template-design-system.md`
- `assets/interaction-patterns/template-micro-interactions.md`
- `assets/ui-generation/full-ui-spec.md`

## Current-Facts Guidance

For questions about current accessibility rules, platform behavior, deadlines, or external tooling, verify with current sources before finalizing guidance. Use `data/sources.json` as the bundled source pack when relevant.
