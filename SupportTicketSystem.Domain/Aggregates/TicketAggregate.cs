using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.Events;
using SupportTicketSystem.Domain.ValueObjects;

namespace SupportTicketSystem.Domain.Aggregates;

/// <summary>
/// Ticket Aggregate Root - main aggregate for ticket management
/// </summary>
public class TicketAggregate
{
    public Ticket Ticket { get; private set; } = null!;
    private readonly List<TicketComment> _comments = new();
    public IReadOnlyCollection<TicketComment> Comments => _comments.AsReadOnly();

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    // EF Core constructor
    protected TicketAggregate()
    {
    }

    private TicketAggregate(Ticket ticket, List<TicketComment>? comments = null)
    {
        Ticket = ticket ?? throw new ArgumentNullException(nameof(ticket));
        _comments = comments ?? new List<TicketComment>();
    }

    /// <summary>
    /// Factory method to create a new TicketAggregate
    /// </summary>
    public static TicketAggregate Create(
        Title title,
        Description description,
        Priority priority,
        Category category,
        UserId createdBy)
    {
        var ticket = Ticket.Create(title, description, priority, category, createdBy);
        var aggregate = new TicketAggregate(ticket);

        // Raise domain event
        aggregate.AddDomainEvent(new TicketCreatedEvent(
            ticket.Id.Value,
            title.Value,
            createdBy.Value,
            ticket.CreatedAt
        ));

        return aggregate;
    }

    /// <summary>
    /// Change the status of the ticket
    /// </summary>
    public void ChangeStatus(TicketStatus newStatus)
    {
        if (Ticket.Status.Equals(newStatus))
            return;

        var oldStatus = Ticket.Status;
        Ticket.UpdateStatus(newStatus);

        // Raise domain event
        AddDomainEvent(new TicketStatusChangedEvent(
            Ticket.Id.Value,
            oldStatus.Value,
            newStatus.Value,
            DateTime.UtcNow
        ));
    }

    /// <summary>
    /// Assign ticket to a user
    /// </summary>
    public void AssignTo(UserId userId)
    {
        if (Ticket.AssignedTo?.Equals(userId) == true)
            return;

        var previousAssignee = Ticket.AssignedTo;
        Ticket.AssignTo(userId);

        // Raise domain event
        AddDomainEvent(new TicketAssignedEvent(
            Ticket.Id.Value,
            previousAssignee?.Value,
            userId.Value,
            DateTime.UtcNow
        ));
    }

    /// <summary>
    /// Unassign ticket from current assignee
    /// </summary>
    public void Unassign()
    {
        if (Ticket.AssignedTo == null)
            return;

        var previousAssignee = Ticket.AssignedTo;
        Ticket.Unassign();

        // Raise domain event
        AddDomainEvent(new TicketAssignedEvent(
            Ticket.Id.Value,
            previousAssignee.Value,
            null,
            DateTime.UtcNow
        ));
    }

    /// <summary>
    /// Update ticket priority
    /// </summary>
    public void UpdatePriority(Priority newPriority)
    {
        if (Ticket.Priority.Equals(newPriority))
            return;

        Ticket.UpdatePriority(newPriority);
    }

    /// <summary>
    /// Add a comment to the ticket
    /// </summary>
    public void AddComment(string message, UserId createdBy)
    {
        var comment = TicketComment.Create(message, createdBy);
        _comments.Add(comment);

        // Raise domain event
        AddDomainEvent(new TicketCommentAddedEvent(
            Ticket.Id.Value,
            comment.CommentId,
            message,
            createdBy.Value,
            comment.CreatedAt
        ));
    }

    /// <summary>
    /// Get a comment by ID
    /// </summary>
    public TicketComment? GetComment(Guid commentId)
    {
        return _comments.FirstOrDefault(c => c.CommentId == commentId);
    }

    /// <summary>
    /// Add domain event
    /// </summary>
    public void AddDomainEvent(IDomainEvent domainEvent)
    {
        if (domainEvent == null)
            throw new ArgumentNullException(nameof(domainEvent));

        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Clear all domain events
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
