---
name: software-architect
description: Orchestrates software architecture work across system design, data architecture, API and event contracts, migration planning, architecture decision-making, documentation, operability, security, governance, and business alignment. Use when the user asks for system design, trade-off analysis, migration planning, architecture review, technical strategy, or how to shape or evolve a software system.
compatibility: Works best in repos or workspaces where the agent can inspect code, docs, diagrams, and contracts. No special dependencies required.
metadata:
  author: OpenAI
  version: 2.0.0
  domain: software-architecture
---

# Software Architect

This skill is the single entry point for software architecture work.

Treat the former topic-specific skills as internal reference material, not separate skills. Stay in this skill and use progressive discovery to load only the references and assets needed for the current problem.

This skill exists to turn broad architecture questions into a disciplined recommendation, not a pattern catalog dump. Use it when the user needs an architecture choice, migration plan, system decomposition, integration posture, or an architecture artifact that connects technical decisions to delivery and operational constraints.

## Core operating rule

Architecture work should answer:

1. What problem are we solving?
2. What constraints matter most?
3. What options are plausible?
4. What trade-offs separate those options?
5. What should we do now?
6. What risks remain?
7. What would make us revisit the decision?

## Default load order

Load these first:

- `references/engagement-workflow.md`
- `references/capability-map.md`
- `references/deliverables.md`
- `references/assessment-checklist.md`

Do not bulk-load the domain references below. Pick the smallest relevant set based on the user task.

## Domain map for progressive discovery

### System architecture

Load when the problem is mainly about system shape, service boundaries, scaling, messaging, architectural styles, decomposition, migration sequencing, or cross-service data and communication topology.

References:

- `references/system-architecture/architectural-designs.md`
- `references/system-architecture/quality-attributes.md`
- `references/system-architecture/monolith-vs-microservices.md`
- `references/system-architecture/event-driven-systems.md`
- `references/system-architecture/evolutionary-architecture.md`
- `references/modern-architecture/data-architecture-patterns.md`
- `references/modern-architecture/migration-modernization-guide.md`
- `references/modern-architecture/api-gateway-service-mesh.md`
- `references/modern-architecture/operational-playbook.md`

Examples:

- `assets/examples/system-architecture/order-platform-evolution.md`
- `assets/examples/system-architecture/marketplace-component-sketch.md`

Assets:

- `assets/planning/architecture-blueprint.md`
- `assets/patterns/microservices-template.md`
- `assets/patterns/event-driven-template.md`
- `assets/operations/scalability-checklist.md`

### API and integration design

Load when the problem is about REST, gRPC, events, request and response contracts, idempotency, protocol choice, versioning, or integration boundaries.

References:

- `references/api-design/rest-design.md`
- `references/api-design/grpc-design.md`
- `references/api-design/event-driven-contracts.md`
- `references/api-design/api-style-selection.md`

Examples:

- `assets/examples/api-design/rest/orders-api-acceptance-tests.cs`
- `assets/examples/api-design/rest/orders-controller.cs`
- `assets/examples/api-design/grpc/orders.proto`
- `assets/examples/api-design/grpc/order-service-tests.cs`
- `assets/examples/api-design/grpc/order-service.cs`
- `assets/examples/api-design/events/order-placed.cs`
- `assets/examples/api-design/events/order-placed-handler-tests.cs`
- `assets/examples/api-design/events/order-placed-handler.cs`
- `assets/examples/api-design/events/asyncapi-skeleton.yaml`

### Decision-making under uncertainty

Load when the core problem is ambiguity, reversibility, risk, hard trade-offs, migration danger, or how to structure an ADR or decision record.

References:

- `references/decision-making/decision-taxonomy.md`
- `references/decision-making/risk-and-optionality.md`
- `references/decision-making/decision-records.md`
- `references/decision-making/scenario-example.md`

Assets:

- `assets/decision-making/adr-template.md`
- `assets/decision-making/risk-register-template.md`
- `assets/decision-making/decision-scorecard-template.md`
- `assets/examples/decision-making/modular-monolith-adr.md`

### Documentation and communication

Load when the user needs C4 diagrams, ADRs, review packs, architecture memos, decision logs, or stakeholder-facing explanation.

References:

- `references/documentation/c4-model.md`
- `references/documentation/adrs.md`
- `references/documentation/architecture-review-writing.md`
- `references/documentation/stakeholder-communication.md`

Assets:

- `assets/documentation/c4-system-context-template.md`
- `assets/documentation/c4-container-template.md`
- `assets/documentation/c4-component-template.md`
- `assets/documentation/architecture-decision-log-template.md`
- `assets/examples/documentation/payment-platform-component-diagram.md`
- `assets/examples/documentation/api-contract-review-note.md`

### Operability, security, and governance

Load when the problem is production-readiness, SLOs, observability, reliability, resilience, threat modeling, performance, or architecture governance.

References:

- `references/operability/observability-and-slos.md`
- `references/operability/security-basics.md`
- `references/operability/performance-and-capacity.md`
- `references/operability/governance-checklist.md`

Assets:

- `assets/operability/runbook-template.md`
- `assets/operability/threat-model-template.md`
- `assets/operability/architecture-review-checklist.md`

### Business alignment and technical leadership

Load when the user needs architecture justified in terms of business value, delivery constraints, team topology, roadmap fit, prioritization, or adoption strategy.

References:

- `references/business-alignment/business-alignment.md`
- `references/business-alignment/trade-off-framing.md`
- `references/business-alignment/technical-leadership.md`

Assets:

- `assets/business-alignment/stakeholder-question-list.md`
- `assets/business-alignment/option-comparison-matrix.md`

## Default architecture workflow

### Step 1: Frame the decision

Capture:

- business outcome
- user impact
- timeline
- expected scale
- team size and topology
- operational constraints
- compliance or data sensitivity
- major unknowns

Use `assets/architecture-brief-template.md` when a structured brief helps.

### Step 2: Classify the work

Decide which architecture domains matter most:

- system architecture
- API and integration design
- decision-making under uncertainty
- documentation and communication
- operability, security, and governance
- business alignment and leadership

If more than one applies, sequence them. Load only the references needed for the current slice.

Use this sequencing by default when the task spans multiple slices:

1. system architecture and data boundaries
2. API and integration contracts
3. operability, security, and governance
4. decision record and stakeholder artifact

### Step 3: Generate options

For each option, state:

- what it is
- why it fits
- where it fails
- what complexity it adds
- what operational burden it introduces
- what data-consistency model it assumes
- what migration path it implies

### Step 4: Recommend

Do not stop at describing options.

The recommendation should state:

- the chosen option
- why it wins now
- what assumptions it depends on
- what would make you revisit it later

### Step 5: Produce only the needed artifact

Common outputs:

- architecture brief
- architecture blueprint
- ADR
- C4 diagrams
- API contract notes
- migration plan
- architecture review summary
- risk register

Use `assets/architecture-review-template.md` for formal assessments.

## Heuristics

- Prefer a modular monolith over premature microservices.
- Prefer managed services when they remove undifferentiated operational burden.
- Prefer explicit contracts over implicit integration behavior.
- Prefer observability and rollback paths for any non-trivial change.
- Prefer designs that tolerate revision over designs that assume perfect foresight.
- Prefer a single writer and explicit ownership for cross-service data.
- Prefer strangler-style migration over big-bang rewrites.
- Prefer gateway or mesh complexity only when traffic policy, identity, or client-shaping needs justify it.

## Current Ecosystem Checks

Load these only when the question explicitly depends on current trends, vendor maturity, or "latest" architecture posture:

- `references/modern-architecture/architecture-trends-2026.md`
- `data/sources.json`

If web access is available, use `data/sources.json` to guide 2-3 authoritative checks and fold the result into the recommendation. If not, answer with durable patterns and clearly label assumptions that may have changed.

## Output Requirements

Every architecture recommendation should include:

- concrete technology or topology choices when the user needs a build path
- what not to build yet
- team or ownership implications when they materially affect the choice
- measurable review triggers or success signals

## Final answer pattern

Use this structure unless the user asks otherwise:

1. Context
2. Key constraints
3. Options
4. Trade-offs
5. Recommendation
6. Risks and mitigations
7. Next artifact or next decision
