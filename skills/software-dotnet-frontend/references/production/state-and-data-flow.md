# State and Data Flow for .NET Frontend

Use this reference when the task involves component state, page state, form flows, cached data, cross-screen coordination, or shared UI behavior in Blazor or .NET MAUI.

## Core Distinction

Keep these categories separate:

- remote application data
- local UI state
- navigation state
- form draft state
- persisted user preference state

The main mistake to avoid is storing everything in one global state mechanism.

## Classification Guide

- API-backed business entities -> remote application data
- current tab, expanded panel, modal visibility -> local UI state
- route/query/selected item context -> navigation state
- in-progress form values -> form draft state
- theme, remembered filters, app preferences -> persisted user preference state

## Blazor Guidance

- Prefer scoped state per page or feature before introducing app-wide containers.
- Keep cascading values focused; broad cascades can create avoidable rerenders.
- Treat service-based state containers as explicit feature-level dependencies, not a default.
- Keep fetch and mutation logic out of display components when possible.
- Make loading, empty, error, and success transitions explicit in the component model.

## .NET MAUI Guidance

- Keep view models small and screen-oriented.
- Do not centralize unrelated feature state in one app-wide view model.
- Separate transient UI state from persisted app settings.
- Keep navigation-driven state explicit so resume/back behavior remains predictable.
- For network-backed state, define refresh, retry, and stale-data behavior intentionally.

## Anti-Patterns

- using one global store for all data and UI concerns
- duplicating remote data into multiple client-side caches without ownership
- coupling state transitions directly to visual components with no abstraction boundary
- hiding navigation state inside arbitrary services
- long-lived mutable shared objects with unclear ownership

## Decision Rule

Pick the smallest state scope that matches the problem:

1. component-local
2. screen/page-local
3. feature-scoped shared state
4. application-level shared state

Escalate only when the smaller scope clearly fails.
