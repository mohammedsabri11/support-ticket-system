using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for TicketEntity
/// </summary>
public class TicketConfiguration : IEntityTypeConfiguration<TicketEntity>
{
    public void Configure(EntityTypeBuilder<TicketEntity> builder)
    {
        builder.ToTable("Tickets");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .IsRequired()
            .HasColumnName("Id");

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnName("Title");

        builder.Property(t => t.Description)
            .IsRequired()
            .HasMaxLength(2000)
            .HasColumnName("Description");

        builder.Property(t => t.Priority)
            .IsRequired()
            .HasMaxLength(20)
            .HasColumnName("Priority");

        builder.Property(t => t.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasColumnName("Status");

        builder.Property(t => t.Category)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnName("Category");

        builder.Property(t => t.CreatedAt)
            .IsRequired()
            .HasColumnName("CreatedAt");

        builder.Property(t => t.UpdatedAt)
            .IsRequired(false)
            .HasColumnName("UpdatedAt");

        builder.Property(t => t.CreatedBy)
            .IsRequired()
            .HasColumnName("CreatedBy");

        builder.Property(t => t.AssignedTo)
            .IsRequired(false)
            .HasColumnName("AssignedTo");

        // Configure one-to-many relationship with Comments
        builder.HasMany(t => t.Comments)
            .WithOne(c => c.Ticket)
            .HasForeignKey(c => c.TicketId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

