using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SupportTicketSystem.Domain.ValueObjects;

namespace SupportTicketSystem.Infrastructure.Persistence.Configurations;

/// <summary>
/// Value object converters for EF Core
/// </summary>
public static class ValueObjectConversions
{
    public static ValueConverter<Priority, string> PriorityConverter()
    {
        return new ValueConverter<Priority, string>(
            v => v.Value,
            v => Priority.Create(v));
    }

    public static ValueConverter<TicketStatus, string> TicketStatusConverter()
    {
        return new ValueConverter<TicketStatus, string>(
            v => v.Value,
            v => TicketStatus.Create(v));
    }

    public static ValueConverter<Title, string> TitleConverter()
    {
        return new ValueConverter<Title, string>(
            v => v.Value,
            v => Title.Create(v));
    }

    public static ValueConverter<Description, string> DescriptionConverter()
    {
        return new ValueConverter<Description, string>(
            v => v.Value,
            v => Description.Create(v));
    }

    public static ValueConverter<Category, string> CategoryConverter()
    {
        return new ValueConverter<Category, string>(
            v => v.Value,
            v => Category.Create(v));
    }

    public static ValueConverter<UserId, Guid> UserIdConverter()
    {
        return new ValueConverter<UserId, Guid>(
            v => v.Value,
            v => UserId.Create(v));
    }

    public static ValueConverter<TicketId, Guid> TicketIdConverter()
    {
        return new ValueConverter<TicketId, Guid>(
            v => v.Value,
            v => TicketId.Create(v));
    }
}

