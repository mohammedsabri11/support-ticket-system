using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using SupportTicketSystem.Domain.Aggregates;
using SupportTicketSystem.Domain.Interfaces;
using SupportTicketSystem.Domain.ValueObjects;
using SupportTicketSystem.Infrastructure.Persistence;
using SupportTicketSystem.Infrastructure.Repositories;
using SupportTicketSystem.Shared.Events;
using Xunit;

namespace SupportTicketSystem.Infrastructure.Tests.Repositories;

/// <summary>
/// Integration tests for TicketRepository
/// Uses in-memory SQLite for testing
/// </summary>
public class TicketRepositoryTests : IDisposable
{
    private readonly SupportDbContext _context;
    private readonly ITicketRepository _repository;

    public TicketRepositoryTests()
    {
        // Use in-memory database for testing
        var options = new DbContextOptionsBuilder<SupportDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var mockDispatcher = new Mock<IDomainEventDispatcher>();
        _context = new SupportDbContext(options, mockDispatcher.Object);
        _repository = new TicketRepository(_context);

        // Ensure database is created
        _context.Database.EnsureCreated();
    }

    [Fact]
    public async Task AddAsync_ShouldPersistTicket()
    {
        // Arrange
        var title = Title.Create("Test Ticket");
        var description = Description.Create("Test Description");
        var priority = Priority.Medium;
        var category = Category.Technical;
        var createdBy = UserId.Create(Guid.NewGuid());

        var aggregate = TicketAggregate.Create(title, description, priority, category, createdBy);

        // Act
        await _repository.AddAsync(aggregate);
        await _context.SaveChangesAsync();

        // Assert
        var savedTicket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == aggregate.Ticket.Id.Value);
        Assert.NotNull(savedTicket);
        Assert.Equal(aggregate.Ticket.Title.Value, savedTicket.Title);
        Assert.Equal(aggregate.Ticket.Description.Value, savedTicket.Description);
        Assert.Equal(aggregate.Ticket.Priority.Value, savedTicket.Priority);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnTicketAggregate()
    {
        // Arrange
        var title = Title.Create("Test Ticket");
        var description = Description.Create("Test Description");
        var priority = Priority.High;
        var category = Category.BugReport;
        var createdBy = UserId.Create(Guid.NewGuid());

        var aggregate = TicketAggregate.Create(title, description, priority, category, createdBy);
        await _repository.AddAsync(aggregate);
        await _context.SaveChangesAsync();

        var ticketId = aggregate.Ticket.Id;

        // Act
        var retrieved = await _repository.GetByIdAsync(ticketId);

        // Assert
        Assert.NotNull(retrieved);
        Assert.Equal(aggregate.Ticket.Id.Value, retrieved.Ticket.Id.Value);
        Assert.Equal(aggregate.Ticket.Title.Value, retrieved.Ticket.Title.Value);
        Assert.Equal(aggregate.Ticket.Description.Value, retrieved.Ticket.Description.Value);
        Assert.Equal(aggregate.Ticket.Priority.Value, retrieved.Ticket.Priority.Value);
    }

    [Fact]
    public async Task GetByIdAsync_WithComments_ShouldReturnAggregateWithComments()
    {
        // Arrange
        var title = Title.Create("Test Ticket with Comments");
        var description = Description.Create("Test Description");
        var priority = Priority.Medium;
        var category = Category.General;
        var createdBy = UserId.Create(Guid.NewGuid());

        var aggregate = TicketAggregate.Create(title, description, priority, category, createdBy);
        aggregate.AddComment("First comment", createdBy);
        aggregate.AddComment("Second comment", createdBy);

        await _repository.AddAsync(aggregate);
        await _context.SaveChangesAsync();

        var ticketId = aggregate.Ticket.Id;

        // Act
        var retrieved = await _repository.GetByIdAsync(ticketId);

        // Assert
        Assert.NotNull(retrieved);
        Assert.Equal(2, retrieved.Comments.Count);
        Assert.Contains(retrieved.Comments, c => c.Message == "First comment");
        Assert.Contains(retrieved.Comments, c => c.Message == "Second comment");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateTicket()
    {
        // Arrange
        var title = Title.Create("Original Title");
        var description = Description.Create("Original Description");
        var priority = Priority.Low;
        var category = Category.Technical;
        var createdBy = UserId.Create(Guid.NewGuid());

        var aggregate = TicketAggregate.Create(title, description, priority, category, createdBy);
        await _repository.AddAsync(aggregate);
        await _context.SaveChangesAsync();

        // Act - Update status and add comment
        aggregate.ChangeStatus(TicketStatus.InProgress);
        aggregate.AddComment("Status updated", createdBy);
        await _repository.UpdateAsync(aggregate);
        await _context.SaveChangesAsync();

        // Assert
        var updated = await _repository.GetByIdAsync(aggregate.Ticket.Id);
        Assert.NotNull(updated);
        Assert.Equal(TicketStatus.InProgress.Value, updated.Ticket.Status.Value);
        Assert.Single(updated.Comments);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistentId_ShouldReturnNull()
    {
        // Arrange
        var nonExistentId = TicketId.CreateNew();

        // Act
        var result = await _repository.GetByIdAsync(nonExistentId);

        // Assert
        Assert.Null(result);
    }

    public void Dispose()
    {
        _context?.Database.EnsureDeleted();
        _context?.Dispose();
    }
}

