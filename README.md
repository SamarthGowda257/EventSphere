# EventSphere 🎟️

> A production-grade, cloud-native Event Ticketing Platform built on Microsoft Azure.  
> Inspired by Ticketmaster and BookMyShow — designed to support thousands of concurrent users.

---

## Architecture Overview

EventSphere is built as a **microservices system** with an **event-driven backbone**.  
Each service is independently deployable, observable, and scalable.

```
Frontend (React + TypeScript)
        ↓
Azure Front Door (CDN + WAF)
        ↓
Azure API Management (Gateway + Auth)
        ↓
┌──────────────────────────────────────────────┐
│              Microservices                    │
│  Auth | User | Event | Booking | Payment     │
│  Notification | Analytics                    │
└──────────────────────────────────────────────┘
        ↓               ↓              ↓
Azure Service Bus   Azure SQL    Azure Redis
```

## Technology Stack

| Layer | Technology |
|---|---|
| **Frontend** | React 18, TypeScript, Tailwind CSS |
| **Backend** | ASP.NET Core 8, Clean Architecture, CQRS (MediatR) |
| **Databases** | Azure SQL (per service) |
| **Messaging** | Azure Service Bus |
| **Caching** | Azure Cache for Redis |
| **Secrets** | Azure Key Vault (Managed Identity) |
| **Observability** | Application Insights, Azure Monitor |
| **Auth** | JWT RS256, Refresh Tokens, RBAC |
| **IaC** | Azure Bicep |
| **CI/CD** | GitHub Actions |
| **Containers** | Docker, Azure Container Apps |

---

## Microservices

| Service | Responsibility | Port (local) |
|---|---|---|
| `auth-service` | JWT issuance, refresh tokens, RBAC | 5001 |
| `user-service` | Customer/Organizer profile management | 5002 |
| `event-service` | Event CRUD, venue, seating, search | 5003 |
| `booking-service` | Seat reservation, booking lifecycle | 5004 |
| `payment-service` | Payment processing, refunds | 5005 |
| `notification-service` | Email/SMS notifications | 5006 |
| `analytics-service` | Platform metrics and reporting | 5007 |

---

## Getting Started (Local Development)

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [Node.js 20+](https://nodejs.org/)
- [Azure CLI](https://learn.microsoft.com/en-us/cli/azure/install-azure-cli)

### 1. Clone the Repository

```bash
git clone https://github.com/your-org/eventsphere.git
cd eventsphere
```

### 2. Start Infrastructure Dependencies

```bash
# Starts SQL Server, Redis, Service Bus emulator, Azurite (Blob)
docker compose up -d sqlserver redis servicebus azurite
```

### 3. Run a Service

```bash
cd services/auth-service/src/EventSphere.AuthService.API
dotnet run
```

Swagger UI: `https://localhost:5001/swagger`

### 4. Run All Services

```bash
docker compose up
```

---

## Development Roadmap

| Phase | Description | Status |
|---|---|---|
| Phase 1 | Architecture, Scaffold, IaC | ✅ Complete |
| Phase 2 | Authentication Service | ⬜ Upcoming |
| Phase 3 | User Service | ⬜ Planned |
| Phase 4 | Event Service | ⬜ Planned |
| Phase 5 | Booking Service | ⬜ Planned |
| Phase 6 | Payment Service | ⬜ Planned |
| Phase 7 | Notification Service | ⬜ Planned |
| Phase 8 | Analytics Service | ⬜ Planned |
| Phase 9 | Azure Integration | ⬜ Planned |
| Phase 10 | CI/CD | ⬜ Planned |
| Phase 11 | Monitoring | ⬜ Planned |
| Phase 12 | Performance Optimization | ⬜ Planned |

---

## Documentation

All architectural documentation lives in [`/docs`](./docs/):

- [`/docs/architecture`](./docs/architecture/) — System overview, C4 diagrams
- [`/docs/diagrams`](./docs/diagrams/) — ER diagrams, Sequence diagrams
- [`/docs/adr`](./docs/adr/) — Architecture Decision Records
- [`/docs/deployment`](./docs/deployment/) — Azure resource plan, deployment guide
- [`/docs/api`](./docs/api/) — API documentation

---

## Repository Structure

```
EventSphere/
├── services/           # Independent microservice solutions
│   ├── auth-service/
│   ├── user-service/
│   ├── event-service/
│   ├── booking-service/
│   ├── payment-service/
│   ├── notification-service/
│   └── analytics-service/
├── shared/             # Shared NuGet packages (contracts, infrastructure)
├── frontend/           # React applications
├── infrastructure/     # Bicep IaC templates
├── docs/               # Architecture and API documentation
└── .github/workflows/  # CI/CD pipelines
```

---

## Engineering Principles

This project follows:

- **Clean Architecture** — Domain logic isolated from frameworks and infrastructure
- **SOLID Principles** — Each class has a single reason to change
- **Domain-Driven Design** — Rich domain models, aggregates, value objects
- **Event-Driven Architecture** — Loose coupling via Azure Service Bus
- **12-Factor App** — Config from environment, stateless services, disposability
- **Zero Trust Security** — Every service authenticates; no implicit trust

---

## Contributing

See [`CONTRIBUTING.md`](./CONTRIBUTING.md) for development guidelines.

---

## License

MIT License. See [`LICENSE`](./LICENSE) for details.
