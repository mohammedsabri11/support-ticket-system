using MediatR;
using SupportTicketSystem.Application.Queries.GetTicketById;

namespace SupportTicketSystem.Application.Queries.GetTicketById;

/// <summary>
/// Query to get a ticket by ID
/// </summary>
public class GetTicketByIdQuery : IRequest<GetTicketByIdResponse?>
{
    public Guid TicketId { get; set; }
}

