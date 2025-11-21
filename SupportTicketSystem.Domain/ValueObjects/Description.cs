namespace SupportTicketSystem.Domain.ValueObjects;

/// <summary>
/// Description Value Object - represents a ticket description
/// </summary>
public class Description
{
    public string Value { get; }

    private Description(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Description cannot be null or empty", nameof(value));
        }

        if (value.Length > 2000)
        {
            throw new ArgumentException("Description cannot exceed 2000 characters", nameof(value));
        }

        Value = value.Trim();
    }

    public static Description Create(string value)
    {
        return new Description(value);
    }

    public static Description? FromString(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return new Description(value);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Description other)
            return false;

        return Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public static implicit operator string(Description description) => description.Value;
}

