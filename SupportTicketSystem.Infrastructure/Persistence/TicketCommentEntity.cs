namespace SupportTicketSystem.Infrastructure.Persistence;

/// <summary>
/// Persistence entity for TicketComment - represents database schema
/// </summary>
public class TicketCommentEntity
{
    public Guid CommentId { get; set; }
    public Guid TicketId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }

    // Navigation property
    public TicketEntity Ticket { get; set; } = null!;
}

