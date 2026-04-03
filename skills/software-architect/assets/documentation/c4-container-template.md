# C4 container template

## System

## Containers

- Web app
- API
- Worker
- Database
- Event broker

```mermaid
flowchart LR
    User --> Web[Web App]
    Web --> Api[API]
    Api --> Db[(Database)]
    Api --> Broker[(Event Broker)]
    Broker --> Worker[Worker]
```

## Notes
