using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Domain.Aggregates;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.Interfaces;
using SupportTicketSystem.Domain.ValueObjects;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Repositories;

/// <summary>
/// Ticket repository implementation
/// </summary>
public class TicketRepository : ITicketRepository
{
    private readonly SupportDbContext _context;

    public TicketRepository(SupportDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<TicketAggregate?> GetByIdAsync(TicketId ticketId, CancellationToken cancellationToken = default)
    {
        var ticketEntity = await _context.Tickets
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == ticketId.Value, cancellationToken);

        if (ticketEntity == null)
            return null;

        return MapToAggregate(ticketEntity);
    }

    public async Task<IEnumerable<TicketAggregate>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var ticketEntities = await _context.Tickets
            .Include(t => t.Comments)
            .ToListAsync(cancellationToken);

        return ticketEntities.Select(MapToAggregate);
    }

    public async Task<TicketAggregate> AddAsync(TicketAggregate aggregate, CancellationToken cancellationToken = default)
    {
        var ticketEntity = MapToEntity(aggregate);
        _context.Tickets.Add(ticketEntity);
        return aggregate;
    }

    public async Task UpdateAsync(TicketAggregate aggregate, CancellationToken cancellationToken = default)
    {
        var ticketEntity = await _context.Tickets
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == aggregate.Ticket.Id.Value, cancellationToken);

        if (ticketEntity == null)
            throw new InvalidOperationException($"Ticket with ID {aggregate.Ticket.Id.Value} not found for update.");

        // Update ticket properties
        ticketEntity.Title = aggregate.Ticket.Title.Value;
        ticketEntity.Description = aggregate.Ticket.Description.Value;
        ticketEntity.Priority = aggregate.Ticket.Priority.Value;
        ticketEntity.Status = aggregate.Ticket.Status.Value;
        ticketEntity.Category = aggregate.Ticket.Category.Value;
        ticketEntity.UpdatedAt = aggregate.Ticket.UpdatedAt;
        ticketEntity.AssignedTo = aggregate.Ticket.AssignedTo?.Value;

        // Update comments - remove deleted, add new
        var existingCommentIds = ticketEntity.Comments.Select(c => c.CommentId).ToHashSet();
        var currentCommentIds = aggregate.Comments.Select(c => c.CommentId).ToHashSet();

        // Remove comments that no longer exist
        var commentsToRemove = ticketEntity.Comments
            .Where(c => !currentCommentIds.Contains(c.CommentId))
            .ToList();
        foreach (var comment in commentsToRemove)
        {
            _context.TicketComments.Remove(comment);
        }

        // Add new comments
        var newComments = aggregate.Comments
            .Where(c => !existingCommentIds.Contains(c.CommentId))
            .ToList();
        foreach (var comment in newComments)
        {
            var commentEntity = new TicketCommentEntity
            {
                CommentId = comment.CommentId,
                TicketId = aggregate.Ticket.Id.Value,
                Message = comment.Message,
                CreatedAt = comment.CreatedAt,
                CreatedBy = comment.CreatedBy.Value
            };
            _context.TicketComments.Add(commentEntity);
        }

        _context.Tickets.Update(ticketEntity);
    }

    public async Task DeleteAsync(TicketAggregate aggregate, CancellationToken cancellationToken = default)
    {
        var ticketEntity = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == aggregate.Ticket.Id.Value, cancellationToken);

        if (ticketEntity != null)
        {
            _context.Tickets.Remove(ticketEntity);
        }
    }

    public async Task<TicketAggregate?> GetByTitleAsync(string title, CancellationToken cancellationToken = default)
    {
        var ticketEntity = await _context.Tickets
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Title == title, cancellationToken);

        if (ticketEntity == null)
            return null;

        return MapToAggregate(ticketEntity);
    }

    /// <summary>
    /// Maps persistence entity to domain aggregate
    /// Rehydration helper - constructs domain objects from persistence data
    /// </summary>
    private TicketAggregate MapToAggregate(TicketEntity entity)
    {
        // Create value objects
        var ticketId = TicketId.Create(entity.Id);
        var title = Title.Create(entity.Title);
        var description = Description.Create(entity.Description);
        var priority = Priority.Create(entity.Priority);
        var status = TicketStatus.Create(entity.Status);
        var category = Category.Create(entity.Category);
        var createdBy = UserId.Create(entity.CreatedBy);
        var assignedTo = entity.AssignedTo.HasValue ? UserId.Create(entity.AssignedTo.Value) : null;

        // Rehydrate Ticket entity using internal constructor via reflection
        // Note: This uses reflection to access internal constructor
        // In production, consider adding a public factory method in Domain for rehydration
        var ticket = RehydrateTicket(
            ticketId,
            title,
            description,
            priority,
            status,
            category,
            createdBy,
            assignedTo,
            entity.CreatedAt,
            entity.UpdatedAt);

        // Rehydrate comments
        var comments = entity.Comments.Select(c =>
        {
            var commentCreatedBy = UserId.Create(c.CreatedBy);
            return RehydrateComment(c.CommentId, c.Message, commentCreatedBy, c.CreatedAt);
        }).ToList();

        // Rehydrate aggregate using reflection to access private constructor
        // Alternative: Add a public static Rehydrate method in TicketAggregate
        return RehydrateAggregate(ticket, comments);
    }

    /// <summary>
    /// Maps domain aggregate to persistence entity
    /// </summary>
    private TicketEntity MapToEntity(TicketAggregate aggregate)
    {
        var entity = new TicketEntity
        {
            Id = aggregate.Ticket.Id.Value,
            Title = aggregate.Ticket.Title.Value,
            Description = aggregate.Ticket.Description.Value,
            Priority = aggregate.Ticket.Priority.Value,
            Status = aggregate.Ticket.Status.Value,
            Category = aggregate.Ticket.Category.Value,
            CreatedAt = aggregate.Ticket.CreatedAt,
            UpdatedAt = aggregate.Ticket.UpdatedAt,
            CreatedBy = aggregate.Ticket.CreatedBy.Value,
            AssignedTo = aggregate.Ticket.AssignedTo?.Value
        };

        // Map comments
        entity.Comments = aggregate.Comments.Select(c => new TicketCommentEntity
        {
            CommentId = c.CommentId,
            TicketId = aggregate.Ticket.Id.Value,
            Message = c.Message,
            CreatedAt = c.CreatedAt,
            CreatedBy = c.CreatedBy.Value
        }).ToList();

        return entity;
    }

    /// <summary>
    /// Rehydrates Ticket entity from persistence data
    /// Uses reflection to access internal constructor
    /// </summary>
    private Ticket RehydrateTicket(
        TicketId id,
        Title title,
        Description description,
        Priority priority,
        TicketStatus status,
        Category category,
        UserId createdBy,
        UserId? assignedTo,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        // Use reflection to call internal constructor
        var ticketType = typeof(Ticket);
        var constructor = ticketType.GetConstructor(
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
            null,
            new[] 
            { 
                typeof(TicketId), 
                typeof(Title), 
                typeof(Description), 
                typeof(Priority), 
                typeof(TicketStatus), 
                typeof(Category), 
                typeof(UserId), 
                typeof(DateTime) 
            },
            null);

        if (constructor == null)
            throw new InvalidOperationException("Cannot find internal Ticket constructor for rehydration.");

        var ticket = (Ticket)constructor.Invoke(new object[] 
        { 
            id, 
            title, 
            description, 
            priority, 
            status, 
            category, 
            createdBy, 
            createdAt 
        });

        // Set assignedTo and updatedAt using reflection
        if (assignedTo != null)
        {
            var assignedToProperty = ticketType.GetProperty("AssignedTo", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            assignedToProperty?.SetValue(ticket, assignedTo);
        }

        if (updatedAt.HasValue)
        {
            var updatedAtProperty = ticketType.GetProperty("UpdatedAt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            updatedAtProperty?.SetValue(ticket, updatedAt);
        }

        return ticket;
    }

    /// <summary>
    /// Rehydrates TicketComment entity from persistence data
    /// </summary>
    private TicketComment RehydrateComment(Guid commentId, string message, UserId createdBy, DateTime createdAt)
    {
        var commentType = typeof(TicketComment);
        var constructor = commentType.GetConstructor(
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
            null,
            new[] { typeof(Guid), typeof(string), typeof(UserId), typeof(DateTime) },
            null);

        if (constructor == null)
            throw new InvalidOperationException("Cannot find internal TicketComment constructor for rehydration.");

        return (TicketComment)constructor.Invoke(new object[] { commentId, message, createdBy, createdAt });
    }

    /// <summary>
    /// Rehydrates TicketAggregate from persistence data
    /// Uses reflection to access private constructor
    /// </summary>
    private TicketAggregate RehydrateAggregate(Ticket ticket, List<TicketComment> comments)
    {
        var aggregateType = typeof(TicketAggregate);
        var constructor = aggregateType.GetConstructor(
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
            null,
            new[] { typeof(Ticket), typeof(List<TicketComment>) },
            null);

        if (constructor == null)
            throw new InvalidOperationException("Cannot find internal TicketAggregate constructor for rehydration.");

        var aggregate = (TicketAggregate)constructor.Invoke(new object[] { ticket, comments });

        // Restore comments collection using reflection
        var commentsField = aggregateType.GetField("_comments", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (commentsField != null)
        {
            commentsField.SetValue(aggregate, comments);
        }

        return aggregate;
    }
}
