# Testing and Release Gates for .NET Frontend

Use this reference when the task involves UI verification strategy, release confidence, regression prevention, or how much test coverage a frontend change actually needs.

## Testing Pyramid

Apply the same shape used in strong frontend engineering:

- many fast unit tests for pure logic
- fewer component or view-model tests for interaction behavior
- a smaller set of integration tests for feature workflows
- a very small number of end-to-end tests for critical journeys

## What to Test

### Unit Level

- formatters, converters, validators
- view-model logic
- state transition helpers
- command enablement/disablement rules

### Component / View Level

- rendered states
- interaction behavior
- validation messages
- conditional visibility and enablement
- accessibility semantics where tooling supports it

### Integration Level

- screen plus service behavior with mocked dependencies
- navigation and feature workflow transitions
- retry, offline, and degraded state handling

### End-to-End Level

- sign-in or startup critical path
- one or two highest-value user workflows
- regression-prone cross-screen journeys

## Release Gates

Do not ship without checking:

- build passes for the affected project
- tests pass at the level appropriate to the change
- primary user journey was exercised manually
- accessibility basics were verified
- empty/loading/error states were reviewed
- telemetry or logging exists for meaningful failures

## Anti-Patterns

- relying only on manual testing for state-heavy UI changes
- spending most test effort on brittle full-app UI automation
- snapshot-style tests with low behavioral value
- testing framework internals instead of user-visible behavior
- shipping UI changes without checking degraded network or failure states
