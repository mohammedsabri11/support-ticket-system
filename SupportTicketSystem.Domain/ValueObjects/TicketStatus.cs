namespace SupportTicketSystem.Domain.ValueObjects;

/// <summary>
/// Ticket Status Value Object - immutable ticket status
/// </summary>
public class TicketStatus
{
    public string Value { get; }

    private TicketStatus(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("TicketStatus cannot be null or empty", nameof(value));
        }

        var validStatuses = new[] { "Open", "InProgress", "Resolved", "Closed" };
        if (!validStatuses.Contains(value))
        {
            throw new ArgumentException($"Invalid status value: {value}. Valid values are: Open, InProgress, Resolved, Closed", nameof(value));
        }

        Value = value;
    }

    // Factory methods
    public static TicketStatus Open => new("Open");
    public static TicketStatus InProgress => new("InProgress");
    public static TicketStatus Resolved => new("Resolved");
    public static TicketStatus Closed => new("Closed");

    public static TicketStatus Create(string value)
    {
        return new TicketStatus(value);
    }

    public static TicketStatus? FromString(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return new TicketStatus(value);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not TicketStatus other)
            return false;

        return Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public static implicit operator string(TicketStatus status) => status.Value;
}

