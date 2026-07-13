# Architecture Decision Record: Microservices

## Context
EventSphere needs to handle extreme traffic spikes during popular event ticket drops while maintaining high availability for browsing and other organizer functions. A monolithic architecture scales the entire application based on the bottleneck of the most constrained resource, which is inefficient and brittle.

## Decision
We will adopt a **Microservices Architecture**. The system will be divided into bounded contexts:
- Auth Service
- User Service
- Event Service
- Booking Service
- Payment Service
- Notification Service
- Analytics Service

## Consequences

### Positive
- **Independent Scalability:** The Booking Service can scale horizontally to handle ticket spikes without requiring the User or Event services to scale.
- **Fault Isolation:** If the Payment Service goes down, users can still browse events and create holds (bookings stay pending).
- **Independent Deployment:** Teams can deploy services independently without coordinating a monolith release.
- **Technology Diversity:** Allows choosing the right tool for the job (e.g., Python for Analytics, .NET for Booking).

### Negative
- **Operational Complexity:** Requires sophisticated monitoring, distributed tracing, and CI/CD.
- **Data Consistency:** Cross-service data requires eventual consistency and Saga patterns instead of simple distributed transactions.
- **Network Latency:** In-memory calls are replaced by network calls.
