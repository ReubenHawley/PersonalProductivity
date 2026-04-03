# gRPC design

gRPC is a strong choice for internal service communication when performance, typing, and streaming matter.

## Good gRPC practices

- design protobuf contracts first
- keep service methods cohesive and narrow
- prefer explicit request and response messages
- version with backward-compatible schema evolution
- document field behavior and optionality
- define rich status behavior and validation semantics
- use streaming only when it adds real value

## Where gRPC shines

- service-to-service communication
- strongly typed platform APIs
- low-latency internal calls
- streaming telemetry or real-time feeds

## Common mistakes

- exposing gRPC directly where clients need REST-like compatibility
- stuffing too much into one service
- weak schema governance
- poor handling of deadlines, retries, and status codes
