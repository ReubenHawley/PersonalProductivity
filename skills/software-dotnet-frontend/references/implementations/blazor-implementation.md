# Blazor Implementation Guidance

Use this reference when the target implementation is Blazor.

## Implementation Lens

- preserve routing, render modes, DI, and component conventions already used by the app
- prefer the code-behind pattern for pages and components: co-located `.razor`, `.razor.cs`, and `.razor.css`
- keep markup declarative and move non-trivial behavior out of dense inline code

## Design-to-Implementation Mapping

- layout and hierarchy should be expressed in component structure first
- use CSS and tokens for visual consistency before adding JS
- prefer semantic HTML and accessible attributes in Razor markup
- keep page/component behavior in `.razor.cs` and keep `.razor` focused on structure and states

## Motion and Interaction

- prefer CSS transitions for common interaction states
- use JS interop only when Blazor-native mechanisms are insufficient
- keep transitions subtle and purposeful

## State Handling

- loading, empty, and error states should be explicit in component markup
- keep state branching readable; split components before large conditional trees form

## Gotchas

- shipping generic component libraries without adapting them to the product’s hierarchy
- overusing custom JS for behavior Blazor can already model
- mixing visual logic, domain logic, and data-fetching into one large Razor file
