# Marketplace component sketch

```mermaid
flowchart LR
    UI[Buyer and Seller Apps] --> BFF[Marketplace API]
    BFF --> Catalog[Catalog Module]
    BFF --> Orders[Orders Module]
    BFF --> Payments[Payments Service]
    Orders --> EventBus[(Event Bus)]
    Payments --> EventBus
    EventBus --> Notifications[Notifications Consumer]
    EventBus --> Analytics[Analytics Consumer]
```

## Reading notes

- Marketplace API is a stable client-facing surface
- Catalog and Orders can begin as modules in one deployable system
- Payments is separated earlier if compliance, gateway complexity, or release independence justifies it
- Notifications and Analytics consume facts asynchronously
