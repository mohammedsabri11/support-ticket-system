namespace SupportTicketSystem.Domain.ValueObjects;

/// <summary>
/// Title Value Object - represents a ticket title
/// </summary>
public class Title
{
    public string Value { get; }

    private Title(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Title cannot be null or empty", nameof(value));
        }

        if (value.Length > 200)
        {
            throw new ArgumentException("Title cannot exceed 200 characters", nameof(value));
        }

        Value = value.Trim();
    }

    public static Title Create(string value)
    {
        return new Title(value);
    }

    public static Title? FromString(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return new Title(value);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Title other)
            return false;

        return Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public static implicit operator string(Title title) => title.Value;
}

