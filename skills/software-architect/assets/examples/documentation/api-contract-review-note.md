# API contract review note

## Audience

Platform review group

## Scope

Review the proposed Orders API and associated OrderPlaced event contract.

## Key decisions

- REST remains the public contract for partner integrations
- internal payment authorization will use gRPC
- OrderPlaced remains an immutable fact with versioned schema

## Risks

- partner-facing error model is not fully consistent yet
- correlation ids are missing from one event example
- retry and idempotency guidance needs to be attached to the payment create flow

## Required updates

- standardize problem details across endpoints
- add contract version notes
- document duplicate event handling
