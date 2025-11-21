using MediatR;
using SupportTicketSystem.Application.DTOs;

namespace SupportTicketSystem.Application.Queries;

/// <summary>
/// Handler for GetTicketByIdQuery
/// </summary>
public class GetTicketByIdQueryHandler : IRequestHandler<GetTicketByIdQuery, TicketDto?>
{
    public Task<TicketDto?> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        // TODO: Implement business logic
        throw new NotImplementedException();
    }
}

