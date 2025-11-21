using MediatR;
using SupportTicketSystem.Application.DTOs;

namespace SupportTicketSystem.Application.Commands;

/// <summary>
/// Command to create a new ticket
/// </summary>
public class CreateTicketCommand : IRequest<TicketDto>
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
}

