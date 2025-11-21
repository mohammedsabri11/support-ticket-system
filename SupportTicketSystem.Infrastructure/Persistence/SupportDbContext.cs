using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Domain.Aggregates;
using SupportTicketSystem.Domain.Events;
using SupportTicketSystem.Infrastructure.Persistence;
using SupportTicketSystem.Infrastructure.Persistence.Configurations;
using SupportTicketSystem.Shared.Events;

namespace SupportTicketSystem.Infrastructure.Persistence;

/// <summary>
/// Support Ticket System DbContext
/// </summary>
public class SupportDbContext : DbContext
{
    private readonly IDomainEventDispatcher? _domainEventDispatcher;

    public SupportDbContext(DbContextOptions<SupportDbContext> options)
        : base(options)
    {
    }

    public SupportDbContext(
        DbContextOptions<SupportDbContext> options,
        IDomainEventDispatcher? domainEventDispatcher = null)
        : base(options)
    {
        _domainEventDispatcher = domainEventDispatcher;
    }

    public DbSet<TicketEntity> Tickets { get; set; } = null!;
    public DbSet<TicketCommentEntity> TicketComments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SupportDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Save changes first
        var result = await base.SaveChangesAsync(cancellationToken);

        // Dispatch domain events after successful save
        await DispatchDomainEventsAsync(cancellationToken);

        return result;
    }

    /// <summary>
    /// Dispatch domain events from tracked aggregates
    /// </summary>
    protected virtual async Task DispatchDomainEventsAsync(CancellationToken cancellationToken = default)
    {
        if (_domainEventDispatcher == null)
            return;

        // Get all domain events from aggregates that were saved
        // Note: In a real implementation, you would track aggregates and collect their events
        // For now, this is a hook that can be extended
        // The actual event collection happens in repositories when aggregates are loaded/saved
        
        await Task.CompletedTask;
    }
}

