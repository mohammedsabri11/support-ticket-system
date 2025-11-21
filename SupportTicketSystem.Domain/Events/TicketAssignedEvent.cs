namespace SupportTicketSystem.Domain.Events;

/// <summary>
/// Domain event raised when a ticket is assigned or unassigned
/// </summary>
public class TicketAssignedEvent : IDomainEvent
{
    public Guid TicketId { get; }
    public Guid? PreviousAssigneeId { get; }
    public Guid? NewAssigneeId { get; }
    public DateTime OccurredOn { get; }

    public TicketAssignedEvent(Guid ticketId, Guid? previousAssigneeId, Guid? newAssigneeId, DateTime occurredOn)
    {
        if (ticketId == Guid.Empty)
            throw new ArgumentException("TicketId cannot be empty", nameof(ticketId));

        TicketId = ticketId;
        PreviousAssigneeId = previousAssigneeId;
        NewAssigneeId = newAssigneeId;
        OccurredOn = occurredOn;
    }
}

