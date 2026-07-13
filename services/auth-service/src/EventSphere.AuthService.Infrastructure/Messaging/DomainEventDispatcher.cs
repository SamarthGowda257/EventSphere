using EventSphere.AuthService.Application.Interfaces;
using EventSphere.AuthService.Domain.DomainEvents;
using Microsoft.Extensions.Logging;

namespace EventSphere.AuthService.Infrastructure.Messaging;

public sealed class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly ILogger<DomainEventDispatcher> _logger;

    public DomainEventDispatcher(ILogger<DomainEventDispatcher> logger)
    {
        _logger = logger;
    }

    public Task DispatchAsync(IReadOnlyCollection<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in domainEvents)
        {
            // Placeholder: In a real implementation, this would either:
            // 1. Publish to an internal MediatR pipeline
            // 2. Map to an Integration Event and publish to Service Bus (via Outbox pattern ideally)
            _logger.LogInformation("Dispatching domain event: {EventName} with ID: {EventId}", domainEvent.GetType().Name, domainEvent.EventId);
        }

        return Task.CompletedTask;
    }
}
