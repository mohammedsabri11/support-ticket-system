using SupportTicketSystem.Domain.ValueObjects;

namespace SupportTicketSystem.Domain.Entities;

/// <summary>
/// TicketComment entity - child entity within TicketAggregate
/// </summary>
public class TicketComment
{
    public Guid CommentId { get; private set; }
    public string Message { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public UserId CreatedBy { get; private set; } = null!;

    // EF Core constructor
    private TicketComment()
    {
    }

    internal TicketComment(Guid commentId, string message, UserId createdBy, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Comment message cannot be null or empty", nameof(message));
        }

        if (message.Length > 1000)
        {
            throw new ArgumentException("Comment message cannot exceed 1000 characters", nameof(message));
        }

        CommentId = commentId;
        Message = message.Trim();
        CreatedBy = createdBy ?? throw new ArgumentNullException(nameof(createdBy));
        CreatedAt = createdAt;
    }

    public static TicketComment Create(string message, UserId createdBy)
    {
        return new TicketComment(
            Guid.NewGuid(),
            message,
            createdBy,
            DateTime.UtcNow
        );
    }
}

