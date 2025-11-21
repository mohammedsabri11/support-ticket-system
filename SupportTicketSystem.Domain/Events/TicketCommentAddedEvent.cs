namespace SupportTicketSystem.Domain.Events;

/// <summary>
/// Domain event raised when a comment is added to a ticket
/// </summary>
public class TicketCommentAddedEvent : IDomainEvent
{
    public Guid TicketId { get; }
    public Guid CommentId { get; }
    public string Message { get; }
    public Guid CreatedBy { get; }
    public DateTime OccurredOn { get; }

    public TicketCommentAddedEvent(Guid ticketId, Guid commentId, string message, Guid createdBy, DateTime occurredOn)
    {
        if (ticketId == Guid.Empty)
            throw new ArgumentException("TicketId cannot be empty", nameof(ticketId));

        if (commentId == Guid.Empty)
            throw new ArgumentException("CommentId cannot be empty", nameof(commentId));

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Message cannot be null or empty", nameof(message));

        if (createdBy == Guid.Empty)
            throw new ArgumentException("CreatedBy cannot be empty", nameof(createdBy));

        TicketId = ticketId;
        CommentId = commentId;
        Message = message;
        CreatedBy = createdBy;
        OccurredOn = occurredOn;
    }
}

