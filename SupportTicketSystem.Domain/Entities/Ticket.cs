using SupportTicketSystem.Domain.ValueObjects;

namespace SupportTicketSystem.Domain.Entities;

/// <summary>
/// Ticket entity - root entity within TicketAggregate
/// </summary>
public class Ticket
{
    public TicketId Id { get; private set; } = null!;
    public Title Title { get; private set; } = null!;
    public Description Description { get; private set; } = null!;
    public Priority Priority { get; private set; } = null!;
    public TicketStatus Status { get; private set; } = null!;
    public Category Category { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public UserId CreatedBy { get; private set; } = null!;
    public UserId? AssignedTo { get; private set; }

    // EF Core constructor
    private Ticket()
    {
    }

    internal Ticket(
        TicketId id,
        Title title,
        Description description,
        Priority priority,
        TicketStatus status,
        Category category,
        UserId createdBy,
        DateTime createdAt)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Priority = priority ?? throw new ArgumentNullException(nameof(priority));
        Status = status ?? throw new ArgumentNullException(nameof(status));
        Category = category ?? throw new ArgumentNullException(nameof(category));
        CreatedBy = createdBy ?? throw new ArgumentNullException(nameof(createdBy));
        CreatedAt = createdAt;
    }

    public static Ticket Create(
        Title title,
        Description description,
        Priority priority,
        Category category,
        UserId createdBy)
    {
        return new Ticket(
            TicketId.CreateNew(),
            title,
            description,
            priority,
            TicketStatus.Open,
            category,
            createdBy,
            DateTime.UtcNow
        );
    }

    internal void UpdateStatus(TicketStatus newStatus)
    {
        if (Status.Equals(newStatus))
            return;

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }

    internal void AssignTo(UserId userId)
    {
        if (AssignedTo?.Equals(userId) == true)
            return;

        AssignedTo = userId;
        UpdatedAt = DateTime.UtcNow;
    }

    internal void Unassign()
    {
        AssignedTo = null;
        UpdatedAt = DateTime.UtcNow;
    }

    internal void UpdatePriority(Priority newPriority)
    {
        if (Priority.Equals(newPriority))
            return;

        Priority = newPriority;
        MarkAsUpdated();
    }

    internal void MarkAsUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
