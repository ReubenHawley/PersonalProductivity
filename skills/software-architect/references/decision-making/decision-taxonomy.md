# Decision taxonomy

## Reversible decisions

These are cheap to undo.

Examples:

- logging library
- internal helper package
- format of a low-impact report

Bias:

- move quickly
- avoid over-analysis

## Irreversible or expensive decisions

These are hard or costly to unwind.

Examples:

- system decomposition strategy
- core data model
- multi-region consistency model
- public API contract shape
- event schema that many teams will consume

Bias:

- gather evidence
- create ADRs
- define review triggers

## Decision test

Ask:

- How much code, data, process, and organizational change is required to undo this?
- How many teams or clients would be affected?
- How visible is failure?
