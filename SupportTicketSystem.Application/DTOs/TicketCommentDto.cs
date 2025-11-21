namespace SupportTicketSystem.Application.DTOs;

/// <summary>
/// Ticket Comment Data Transfer Object
/// </summary>
public class TicketCommentDto
{
    public Guid CommentId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }
}

