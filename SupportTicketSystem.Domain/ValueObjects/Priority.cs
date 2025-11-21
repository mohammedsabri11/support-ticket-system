namespace SupportTicketSystem.Domain.ValueObjects;

/// <summary>
/// Priority Value Object - immutable priority level
/// </summary>
public class Priority
{
    public string Value { get; }

    private Priority(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Priority cannot be null or empty", nameof(value));
        }

        var validPriorities = new[] { "Low", "Medium", "High", "Critical" };
        if (!validPriorities.Contains(value))
        {
            throw new ArgumentException($"Invalid priority value: {value}. Valid values are: Low, Medium, High, Critical", nameof(value));
        }

        Value = value;
    }

    // Factory methods
    public static Priority Low => new("Low");
    public static Priority Medium => new("Medium");
    public static Priority High => new("High");
    public static Priority Critical => new("Critical");

    public static Priority Create(string value)
    {
        return new Priority(value);
    }

    public static Priority? FromString(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return new Priority(value);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Priority other)
            return false;

        return Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public static implicit operator string(Priority priority) => priority.Value;
}

