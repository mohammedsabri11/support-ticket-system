using SupportTicketSystem.Application.DTOs;

namespace SupportTicketSystem.Application.Queries.GetTicketById;

/// <summary>
/// Response for GetTicketByIdQuery
/// </summary>
public class GetTicketByIdResponse
{
    public TicketDto Ticket { get; set; } = null!;
}

