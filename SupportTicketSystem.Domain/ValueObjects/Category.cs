namespace SupportTicketSystem.Domain.ValueObjects;

/// <summary>
/// Category Value Object - represents a ticket category
/// </summary>
public class Category
{
    public string Value { get; }

    private Category(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Category cannot be null or empty", nameof(value));
        }

        if (value.Length > 50)
        {
            throw new ArgumentException("Category cannot exceed 50 characters", nameof(value));
        }

        Value = value.Trim();
    }

    public static Category Create(string value)
    {
        return new Category(value);
    }

    public static Category? FromString(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return new Category(value);
    }

    // Common categories
    public static Category Technical => new("Technical");
    public static Category Billing => new("Billing");
    public static Category FeatureRequest => new("Feature Request");
    public static Category BugReport => new("Bug Report");
    public static Category General => new("General");

    public override bool Equals(object? obj)
    {
        if (obj is not Category other)
            return false;

        return Value == other.Value;
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public static implicit operator string(Category category) => category.Value;
}

