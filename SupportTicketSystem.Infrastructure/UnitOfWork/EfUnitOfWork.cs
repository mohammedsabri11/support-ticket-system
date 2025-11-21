using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.UnitOfWork;

/// <summary>
/// Entity Framework implementation of Unit of Work
/// </summary>
public class EfUnitOfWork : IUnitOfWork
{
    private readonly SupportDbContext _context;

    public EfUnitOfWork(SupportDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // SaveChangesAsync in SupportDbContext already handles domain event dispatching
        return await _context.SaveChangesAsync(cancellationToken);
    }
}

