namespace SupportTicketSystem.Domain.ValueObjects;

/// <summary>
/// UserId Value Object - represents a user identifier
/// </summary>
public class UserId
{
    public Guid Value { get; }

    private UserId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("UserId cannot be empty Guid", nameof(value));
        }

        Value = value;
    }

    public static UserId Create(Guid value)
    {
        return new UserId(value);
    }

    public static UserId CreateNew()
    {
        return new UserId(Guid.NewGuid());
    }

    public static UserId? FromGuid(Guid? value)
    {
        if (value == null || value == Guid.Empty)
            return null;

        return new UserId(value.Value);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not UserId other)
            return false;

        return Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public static implicit operator Guid(UserId userId) => userId.Value;
}

