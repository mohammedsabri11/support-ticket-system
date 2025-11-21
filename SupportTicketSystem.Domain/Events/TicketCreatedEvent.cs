namespace SupportTicketSystem.Domain.Events;

/// <summary>
/// Domain event raised when a ticket is created
/// </summary>
public class TicketCreatedEvent : IDomainEvent
{
    public Guid TicketId { get; }
    public string Title { get; }
    public Guid CreatedBy { get; }
    public DateTime OccurredOn { get; }

    public TicketCreatedEvent(Guid ticketId, string title, Guid createdBy, DateTime occurredOn)
    {
        if (ticketId == Guid.Empty)
            throw new ArgumentException("TicketId cannot be empty", nameof(ticketId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be null or empty", nameof(title));

        if (createdBy == Guid.Empty)
            throw new ArgumentException("CreatedBy cannot be empty", nameof(createdBy));

        TicketId = ticketId;
        Title = title;
        CreatedBy = createdBy;
        OccurredOn = occurredOn;
    }
}

