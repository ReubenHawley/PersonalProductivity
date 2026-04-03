# Operational Discipline for .NET Frontend

Use this reference when the task is not only about UI composition, but also about shipping a Blazor or .NET MAUI surface safely.

## What Carries Over from General Frontend Engineering

The same production rules still apply:

- choose the smallest implementation that satisfies the user flow
- verify edited surfaces before broad builds
- treat accessibility and performance as release gates
- avoid introducing new state containers or abstractions without checking existing patterns first
- include one prevention note for repeated classes of issue at handoff

## Verification Order

Use the narrowest useful loop first:

1. Build or lint the changed project or component surface.
2. Run targeted tests for the edited feature or page.
3. Run the app path manually for the edited journey.
4. Run broader solution validation once local issues are resolved.

Avoid repeating full solution builds while there are already-known local failures in the edited area.

## Watch For

- Render-mode mismatch between static SSR, interactive server, and interactive WebAssembly Blazor components
- Lifecycle misuse that causes duplicate loads or repeated side effects
- UI logic mixed directly into service, repository, or HTTP client code
- Blocking work on the UI thread in MAUI
- Over-fetching data in component initialization
- Silent failure states with no retry, empty, or degraded-mode UX
- Platform-specific behavior hidden in shared abstractions without explicit intent

## Handoff Requirements

Include:

- exact files changed
- validation commands run
- whether failures were new or pre-existing
- one concrete prevention note if the issue class is likely to recur

## Release Gate Mindset

Do not treat these as optional cleanup:

- keyboard and screen-reader access
- empty, loading, error, offline, and retry states
- performance responsiveness under realistic data volume
- telemetry for important user actions and failure paths
- configuration safety for environment-specific behavior
