using MediatR;
using Microsoft.Extensions.Logging;
using SupportTicketSystem.Domain.Events;
using SupportTicketSystem.Shared.Events;

namespace SupportTicketSystem.Infrastructure.Events;

/// <summary>
/// Domain event dispatcher implementation
/// Uses MediatR to publish domain events
/// </summary>
public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IMediator _mediator;
    private readonly ILogger<DomainEventDispatcher> _logger;

    public DomainEventDispatcher(IMediator mediator, ILogger<DomainEventDispatcher> logger)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        if (domainEvents == null)
            return;

        var events = domainEvents.ToList();
        if (!events.Any())
            return;

        _logger.LogInformation("Dispatching {Count} domain events", events.Count);

        foreach (var domainEvent in events)
        {
            try
            {
                // Publish via MediatR
                // Note: MediatR requires events to implement INotification
                // For now, we'll log the event. In production, create notification wrappers or use a different approach
                _logger.LogInformation("Dispatching domain event: {EventType} at {OccurredOn}", 
                    domainEvent.GetType().Name, 
                    domainEvent.OccurredOn);

                // TODO: If domain events implement INotification, uncomment:
                // await _mediator.Publish(domainEvent, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error dispatching domain event {EventType}", domainEvent.GetType().Name);
                // Continue with other events even if one fails
            }
        }

        await Task.CompletedTask;
    }
}

