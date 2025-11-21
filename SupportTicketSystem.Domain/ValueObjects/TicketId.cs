namespace SupportTicketSystem.Domain.ValueObjects;

/// <summary>
/// TicketId Value Object - represents a ticket identifier
/// </summary>
public class TicketId
{
    public Guid Value { get; }

    private TicketId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("TicketId cannot be empty Guid", nameof(value));
        }

        Value = value;
    }

    public static TicketId Create(Guid value)
    {
        return new TicketId(value);
    }

    public static TicketId CreateNew()
    {
        return new TicketId(Guid.NewGuid());
    }

    public static TicketId? FromGuid(Guid? value)
    {
        if (value == null || value == Guid.Empty)
            return null;

        return new TicketId(value.Value);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not TicketId other)
            return false;

        return Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public static implicit operator Guid(TicketId ticketId) => ticketId.Value;
}

