# Frontend Design Principles

Use this reference for shared visual and interaction principles before loading platform-specific implementation details.

## Composition First

- Start with the primary user task, then the visual structure that supports it.
- Give each section one job and one dominant takeaway.
- Prefer one strong visual anchor over many equal-weight elements.

## Hierarchy

- The most important title or action should be unmistakable in the first scan.
- Use whitespace, alignment, scale, and contrast before adding decoration.
- Avoid layouts where every region competes equally for attention.

## Clarity Over Decoration

- Strong interfaces reduce ambiguity before they add personality.
- Prefer direct labels, stable navigation, and obvious action paths.
- Remove visual chrome that does not clarify state, ownership, or priority.

## Restraint

- Use a limited visual system by default: few font roles, few accent colors, few motion styles.
- Avoid dashboard-card mosaics when layout can do the work.
- Use imagery only when it contributes narrative or product understanding.

## Design Considerations

- primary journey and success condition
- device context and scan behavior
- density tolerance for the target user
- content volatility and state complexity
- trust, clarity, and error recovery needs

## Common Failures

- generic SaaS grids with weak hierarchy
- multiple primary CTAs in one viewport
- decorative motion without informational value
- repeated sections that say the same thing differently
