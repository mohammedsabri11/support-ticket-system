using SupportTicketSystem.Application.Commands;
using SupportTicketSystem.Application.DTOs;

namespace SupportTicketSystem.Application.Interfaces;

/// <summary>
/// Ticket service interface
/// </summary>
public interface ITicketService
{
    Task<TicketDto> CreateTicketAsync(CreateTicketCommand command, CancellationToken cancellationToken = default);
    Task<TicketDto?> GetTicketByIdAsync(Guid id, CancellationToken cancellationToken = default);
}

