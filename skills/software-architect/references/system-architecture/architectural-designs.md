# Common architectural designs

## Layered architecture

A system organized into presentation, application, domain, and data access layers.

Good for:

- clarity
- maintainability
- typical line-of-business systems

Risk:

- rigid dependency flows can become performative architecture rather than useful separation

## Modular monolith

A single deployable unit with strong internal boundaries and explicit modules.

Good for:

- fast delivery with disciplined boundaries
- avoiding premature distribution
- preparing for future extraction without paying the microservices tax today

Risk:

- weak module discipline turns it into a big ball of mud

## Microservices

Independently deployable services with network-based communication.

Good for:

- strong domain separation
- team autonomy
- selective scaling and deployment isolation

Risk:

- operational overhead
- debugging across distributed boundaries
- higher demands on contracts and observability

## Event-driven architecture

Systems react to immutable events over brokers or streams.

Good for:

- decoupled workflows
- asynchronous reactions
- real-time or near-real-time processing

Risk:

- eventual consistency
- hard traceability without good tooling
- schema drift if event governance is weak

## Serverless

Function-oriented, event-triggered, provider-managed compute.

Good for:

- bursty workloads
- operational simplicity
- event handling and glue workflows

Risk:

- platform coupling
- cold starts and limits
- fragmented observability

## Microkernel

Core platform plus extension points or plugins.

Good for:

- products that must be customized or extended by third parties
- platforms, IDEs, enterprise suites

Risk:

- compatibility and lifecycle management for plugins
