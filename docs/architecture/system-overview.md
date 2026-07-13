# EventSphere System Overview

## Core Components
- **Frontend**: React SPA deployed on Azure Static Web Apps.
- **Gateway**: Azure API Management (APIM) handles routing, JWT validation, and rate limiting.
- **Microservices**: Deployed as Azure Container Apps.
- **Databases**: Azure SQL Database (per-service).
- **Messaging**: Azure Service Bus for event-driven async communication.
- **Caching**: Azure Cache for Redis for high-contention scenarios (seat locking).
