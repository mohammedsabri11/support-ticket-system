using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SupportTicketSystem.Domain.Aggregates;
using SupportTicketSystem.Domain.ValueObjects;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Seed;

/// <summary>
/// Database seeder for development data
/// </summary>
public class SupportSeeder
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SupportSeeder> _logger;

    public SupportSeeder(IServiceProvider serviceProvider, ILogger<SupportSeeder> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<SupportDbContext>();

        try
        {
            // Check if database can be connected to
            if (!await context.Database.CanConnectAsync(cancellationToken))
            {
                _logger.LogWarning("Cannot connect to database. Please run migrations first: dotnet ef database update -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi");
                return;
            }

            // Check if database has data
            if (await context.Tickets.AnyAsync(cancellationToken))
            {
                _logger.LogInformation("Database already seeded. Skipping seed operation.");
                return;
            }

            _logger.LogInformation("Seeding database...");

            // Create sample ticket
            var sampleUserId = Guid.NewGuid();
            var sampleTicket = TicketAggregate.Create(
                Title.Create("Sample Support Ticket"),
                Description.Create("This is a sample ticket created during database seeding. It demonstrates the ticket system functionality."),
                Priority.Medium,
                Category.Technical,
                UserId.Create(sampleUserId)
            );

            // Add a sample comment
            sampleTicket.AddComment(
                "This is a sample comment on the ticket.",
                UserId.Create(sampleUserId)
            );

            // Map to entity and add to context
            var ticketEntity = new TicketEntity
            {
                Id = sampleTicket.Ticket.Id.Value,
                Title = sampleTicket.Ticket.Title.Value,
                Description = sampleTicket.Ticket.Description.Value,
                Priority = sampleTicket.Ticket.Priority.Value,
                Status = sampleTicket.Ticket.Status.Value,
                Category = sampleTicket.Ticket.Category.Value,
                CreatedAt = sampleTicket.Ticket.CreatedAt,
                UpdatedAt = sampleTicket.Ticket.UpdatedAt,
                CreatedBy = sampleTicket.Ticket.CreatedBy.Value,
                AssignedTo = sampleTicket.Ticket.AssignedTo?.Value,
                Comments = sampleTicket.Comments.Select(c => new TicketCommentEntity
                {
                    CommentId = c.CommentId,
                    TicketId = sampleTicket.Ticket.Id.Value,
                    Message = c.Message,
                    CreatedAt = c.CreatedAt,
                    CreatedBy = c.CreatedBy.Value
                }).ToList()
            };

            context.Tickets.Add(ticketEntity);
            await context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Database seeded successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding database");
            throw;
        }
    }
}

