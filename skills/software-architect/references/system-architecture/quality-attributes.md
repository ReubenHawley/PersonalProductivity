# Quality attributes

Architecture choices should be justified by quality attributes, not by preference.

## Performance

Questions:

- What latency matters?
- Under what load?
- Is p95 enough, or does p99 matter?

Implications:

- may push toward local calls, caching, co-location, or precomputation

## Scalability

Questions:

- Is scale uniform or isolated to a few hotspots?
- Do you need horizontal independence?

Implications:

- may justify partitioning or service extraction

## Reliability

Questions:

- What failure is acceptable?
- What is the required recovery posture?

Implications:

- affects redundancy, retry design, circuit breakers, and operational readiness

## Maintainability

Questions:

- How many teams change this system?
- How often do core workflows change?

Implications:

- influences modularity, contract clarity, and documentation discipline

## Evolvability

Questions:

- Where is change most likely?
- Which boundaries must remain stable?

Implications:

- pushes toward explicit modules, ports and adapters, or contract versioning

## Cost efficiency

Questions:

- What is the infrastructure budget?
- What level of operational headcount is realistic?

Implications:

- can rule out architecture that is elegant but expensive to run
