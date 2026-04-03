# .NET MAUI Implementation Guidance

Use this reference when the target implementation is .NET MAUI.

## Implementation Lens

- keep layout declarative in XAML where the project follows that pattern
- preserve Shell/navigation structure and existing view model conventions
- use platform-native controls and interaction behavior before reaching for custom handlers

## Design-to-Implementation Mapping

- express hierarchy through layout primitives, spacing, typography, and grouping
- keep visual state and interaction feedback aligned with native mobile expectations
- ensure touch targets, safe areas, and adaptive layouts are part of the implementation plan

## Motion and Interaction

- prefer native animation APIs
- keep animation short and clear enough for mobile contexts
- support reduced-motion expectations where appropriate

## State Handling

- define loading, offline, sync, and degraded states explicitly
- keep state changes clear in XAML bindings and view model outputs

## Gotchas

- importing web layout habits directly into mobile surfaces
- dense desktop-style dashboards on phone screens
- custom handlers added before exhausting standard MAUI controls and styling
