using MediatR;

namespace SupportTicketSystem.Application.Commands.CreateTicket;

/// <summary>
/// Command to create a new ticket
/// </summary>
public class CreateTicketCommand : IRequest<CreateTicketResponse>
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public Guid CreatedBy { get; set; }
    public string Category { get; set; } = string.Empty;
}

