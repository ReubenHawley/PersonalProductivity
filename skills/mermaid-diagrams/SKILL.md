---
name: mermaid-diagrams
description: Create Mermaid diagrams with correct syntax and fit-for-purpose structure. Use when the user asks for a Mermaid diagram, diagram-as-code, architecture visuals, sequence flows, class models, ERDs, C4-style views, state machines, data flow diagrams, or logical architecture diagrams.
---

# Mermaid Diagrams

Use this skill when the user wants a diagram written in Mermaid.

This skill is a single entry point. Do not treat the diagram types as separate skills. Stay in this skill and progressively load only the reference files needed for the requested diagram.

## Core Rules

1. Start by identifying the diagram goal, not the syntax.
2. Pick the simplest Mermaid diagram type that communicates the idea clearly.
3. Prefer readable labels and stable identifiers over visual cleverness.
4. Keep diagrams scoped. If one diagram is overloaded, split it.
5. Output valid Mermaid code first. Add explanation separately.
6. If Mermaid support for a concept is weak, simplify the diagram rather than forcing unsupported syntax.

## Default Workflow

1. Clarify what the diagram must communicate.
2. Choose the diagram type.
3. Load the relevant reference file.
4. Draft a small diagram first.
5. Check for Mermaid syntax risks and readability issues.
6. Return the Mermaid block plus a short explanation if useful.

## Global Writing Guidance

- Use short node labels.
- Avoid crossing concerns in one diagram.
- Use consistent naming for services, entities, and actors.
- Prefer nouns for structures and verbs for transitions or messages.
- Limit the number of node styles and edge label variations.
- For architecture diagrams, optimize for communication over exhaustiveness.
- For code or data diagrams, show only relationships that matter to the question.

## Diagram Selection

- Class model or domain object relationships:
  load `references/class-diagrams.md`
- Data entities, attributes, keys, and cardinality:
  load `references/erd.md`
- System context, container, or component architecture in C4 style:
  load `references/c4-mermaid.md`
- Movement of information between actors, processes, and stores:
  load `references/data-flow-diagrams.md`
- Logical architecture, service boundaries, or layered/module views:
  load `references/logical-architecture.md`
- Time-ordered interactions between participants:
  load `references/sequence-diagrams.md`
- State transitions and event-driven behavior:
  load `references/state-machines.md`

## Shared Syntax Help

Load `references/mermaid-writing-basics.md` when the task needs Mermaid-wide syntax guidance, naming rules, escaping advice, or a quick validation pass.

## Output Pattern

Unless the user asks otherwise, return:

1. A fenced `mermaid` block
2. A short note on what the diagram shows
3. Any key caveat or assumption
