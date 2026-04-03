# Performance and Responsiveness for .NET Frontend

Use this reference when the task involves responsiveness, perceived performance, rendering cost, startup time, layout stability, or interaction smoothness in Blazor or .NET MAUI.

## Shared Performance Principles

The portable concepts from general frontend engineering are:

- prioritize first meaningful content
- avoid heavy work on the interaction path
- stabilize layout early
- defer non-critical work
- measure before optimizing deep internals

## Performance Targets

Use these as practical product-facing targets:

- critical screen content appears quickly and predictably
- primary interactions feel immediate
- no visible layout jump for core content
- list and form interactions stay responsive under realistic data volume

## Blazor Focus Areas

- Avoid unnecessary rerenders from broad state updates.
- Keep expensive calculations out of render paths.
- Use virtualization for large lists and tables.
- Split large pages into focused components with clear parameter boundaries.
- Prefer async loading with explicit skeleton/placeholder states.
- Be deliberate about JS interop on hot paths.

## .NET MAUI Focus Areas

- Keep expensive work off the UI thread.
- Avoid oversized visual trees and deeply nested layouts.
- Use virtualization-friendly controls for long collections.
- Reduce image memory pressure and decode cost.
- Batch state changes where possible to avoid repeated layout passes.
- Measure startup and navigation latency on real devices, not only emulators.

## Common Failure Modes

- loading all data before first render
- large component trees updated by one coarse-grained state change
- repeated network requests from lifecycle misuse
- synchronous data shaping during interaction
- missing reserved space for async content, causing visible jumps
- excessive animations that compete with task completion

## Practical Checks

- Does the first screen show a useful partial state early?
- Can large lists render incrementally or virtually?
- Are loading and retry states explicit?
- Is heavy work deferred, chunked, or moved off the UI thread?
- Is image/media loading constrained to what the current screen needs?
