# C4 component template

## Container

## Components

- Controller or endpoint layer
- Application service
- Domain model
- Repository or gateway
- Integration publisher

```mermaid
flowchart LR
    Endpoint[Endpoint Layer] --> App[Application Service]
    App --> Domain[Domain Model]
    App --> Repo[Repository]
    App --> Publisher[Event Publisher]
    Repo --> Db[(Database)]
```

## Responsibilities

## Key interactions

## Notes
