# Engagement workflow

Use this flow for most architecture problems.

## 1. Discover the decision surface

Capture the forces that actually shape the design:

- business objective
- critical user journey
- data sensitivity
- latency and throughput expectations
- reliability target
- team and ownership model
- delivery horizon
- regulatory or contractual constraints

If any of these are unknown, record them as assumptions.

## 2. Turn the request into architecture questions

Examples:

- "Should we use microservices?" becomes "What boundaries exist, what team autonomy is needed, and what scale or deploy isolation forces service extraction?"
- "How should services talk?" becomes "Which interactions are synchronous, asynchronous, or streaming, and where do strong contracts matter most?"
- "How do we document this?" becomes "Who is the audience and what decisions must the document enable?"

## 3. Name the quality attributes

Pick the few that matter most for this decision:

- performance
- scalability
- reliability
- security
- maintainability
- evolvability
- cost efficiency
- time to market

Do not optimize for all of them equally.

## 4. Generate and compare options

For each option, answer:

- Why would a competent team pick this?
- What pain does it remove?
- What pain does it introduce?
- When does it stop being a good fit?

## 5. Commit with review triggers

A good architecture decision is conditional. Define explicit revisit triggers:

- throughput crosses threshold X
- team count rises above Y
- deployment coupling blocks release cadence
- cost or latency exceeds limit
- compliance changes

## 6. Produce the right artifact

Choose the smallest artifact that moves the decision forward:

- architecture brief for exploration
- ADR for a committed decision
- C4 diagrams for shared understanding
- review memo for governance
- migration plan for execution
