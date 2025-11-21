using SupportTicketSystem.Domain.Aggregates;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.ValueObjects;

namespace SupportTicketSystem.Domain.Interfaces;

/// <summary>
/// Ticket repository interface
/// </summary>
public interface ITicketRepository
{
    Task<TicketAggregate?> GetByIdAsync(TicketId ticketId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TicketAggregate>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TicketAggregate> AddAsync(TicketAggregate aggregate, CancellationToken cancellationToken = default);
    Task UpdateAsync(TicketAggregate aggregate, CancellationToken cancellationToken = default);
    Task DeleteAsync(TicketAggregate aggregate, CancellationToken cancellationToken = default);
    Task<TicketAggregate?> GetByTitleAsync(string title, CancellationToken cancellationToken = default);
}

