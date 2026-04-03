# API style selection

Choose the style by interaction, not preference.

## Prefer REST when

- the client ecosystem is broad
- the contract should be easy to inspect with standard HTTP tooling
- resource semantics are natural
- browser and third-party compatibility matter

## Prefer gRPC when

- communication is internal
- contracts should be strongly typed and code-generated
- latency matters
- streaming is useful

## Prefer events when

- reactions can happen later
- one fact should trigger multiple consumers
- producer and consumers should be decoupled in time and deployment

## Use multiple styles when

- each style has a clear boundary and reason
- the team can govern them consistently
- observability spans the whole flow

## Red flags

- using events for a workflow that truly needs immediate coordination
- exposing gRPC where clients cannot adopt it cleanly
- using REST for internal chatty calls that need stronger typing and better performance
