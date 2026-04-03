# Accessibility and State Design

Use this reference when the task needs UX integrity beyond static visuals.

## Accessibility Baseline

- Treat WCAG 2.2 AA as the default baseline.
- Prefer semantic structure and native controls where possible.
- Ensure visible focus, adequate target sizes, and keyboard reachability.
- Avoid interaction patterns that depend on hover, precise dragging, or memory.

## State Design

Every meaningful screen should consider:

- loading
- empty
- success
- error
- offline
- degraded or partial data

## Feedback Principles

- show response to actions immediately
- prevent errors where possible
- make recovery paths specific and actionable
- never rely on color alone for important state communication

## Motion and Accessibility

- use motion to reinforce change, hierarchy, or continuity
- support reduced-motion behavior
- avoid long or distracting transitions for critical workflows

## Shared Gotchas

- beautiful static mockups with no state behavior
- accessible labels in theory but not in the implemented control tree
- loading placeholders that do not match final layout
- error UI that explains failure but not recovery
