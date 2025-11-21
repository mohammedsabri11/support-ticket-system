namespace SupportTicketSystem.Infrastructure.Persistence;

/// <summary>
/// Persistence entity for Ticket - represents database schema
/// </summary>
public class TicketEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public Guid? AssignedTo { get; set; }

    // Navigation property
    public ICollection<TicketCommentEntity> Comments { get; set; } = new List<TicketCommentEntity>();
}

