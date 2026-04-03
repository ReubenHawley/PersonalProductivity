# Observability and SLOs

## Observability baseline

Every significant architecture should define:

- logs for important state transitions and failures
- metrics for traffic, errors, latency, and saturation
- traces across service boundaries
- correlation identifiers for request chains and event flows

## SLO guidance

Start with the user-visible outcome, not an arbitrary uptime number.

Examples:

- 99.9% of order placement attempts succeed in 30 days
- p95 payment authorization latency below 400 ms
- event processing backlog under 5 minutes

## Alerting rule

Alert on symptoms that matter to users or operators, not on every possible metric spike.
