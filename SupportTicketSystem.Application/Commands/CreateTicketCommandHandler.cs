using MediatR;
using SupportTicketSystem.Application.DTOs;

namespace SupportTicketSystem.Application.Commands;

/// <summary>
/// Handler for CreateTicketCommand
/// </summary>
public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, TicketDto>
{
    public Task<TicketDto> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implement business logic
        throw new NotImplementedException();
    }
}

