using MediatR;

namespace SupportTicketSystem.Application.Commands.AddComment;

/// <summary>
/// Command to add a comment to a ticket
/// </summary>
public class AddCommentCommand : IRequest<Unit>
{
    public Guid TicketId { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid CreatedBy { get; set; }
}

