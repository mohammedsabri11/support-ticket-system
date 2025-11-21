namespace SupportTicketSystem.Domain.Events;

/// <summary>
/// Domain event raised when a ticket status changes
/// </summary>
public class TicketStatusChangedEvent : IDomainEvent
{
    public Guid TicketId { get; }
    public string OldStatus { get; }
    public string NewStatus { get; }
    public DateTime OccurredOn { get; }

    public TicketStatusChangedEvent(Guid ticketId, string oldStatus, string newStatus, DateTime occurredOn)
    {
        if (ticketId == Guid.Empty)
            throw new ArgumentException("TicketId cannot be empty", nameof(ticketId));

        if (string.IsNullOrWhiteSpace(oldStatus))
            throw new ArgumentException("OldStatus cannot be null or empty", nameof(oldStatus));

        if (string.IsNullOrWhiteSpace(newStatus))
            throw new ArgumentException("NewStatus cannot be null or empty", nameof(newStatus));

        TicketId = ticketId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
        OccurredOn = occurredOn;
    }
}

