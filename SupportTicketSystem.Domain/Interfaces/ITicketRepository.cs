using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Domain.Interfaces;

/// <summary>
/// Ticket repository interface
/// </summary>
public interface ITicketRepository : IRepository<Ticket>
{
    Task<Ticket?> GetByTitleAsync(string title, CancellationToken cancellationToken = default);
}

