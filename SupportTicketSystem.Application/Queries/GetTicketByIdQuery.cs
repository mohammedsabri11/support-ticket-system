using MediatR;
using SupportTicketSystem.Application.DTOs;

namespace SupportTicketSystem.Application.Queries;

/// <summary>
/// Query to get a ticket by ID
/// </summary>
public class GetTicketByIdQuery : IRequest<TicketDto?>
{
    public Guid Id { get; set; }
}

