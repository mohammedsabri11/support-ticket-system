namespace SupportTicketSystem.Application.DTOs;

/// <summary>
/// Ticket Data Transfer Object
/// </summary>
public class TicketDto
{
    public Guid TicketId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public Guid? AssignedTo { get; set; }
    public List<TicketCommentDto> Comments { get; set; } = new();
}

