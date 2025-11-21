using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for TicketCommentEntity
/// </summary>
public class TicketCommentConfiguration : IEntityTypeConfiguration<TicketCommentEntity>
{
    public void Configure(EntityTypeBuilder<TicketCommentEntity> builder)
    {
        builder.ToTable("TicketComments");

        builder.HasKey(c => c.CommentId);

        builder.Property(c => c.CommentId)
            .IsRequired()
            .HasColumnName("CommentId");

        builder.Property(c => c.TicketId)
            .IsRequired()
            .HasColumnName("TicketId");

        builder.Property(c => c.Message)
            .IsRequired()
            .HasMaxLength(1000)
            .HasColumnName("Message");

        builder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasColumnName("CreatedAt");

        builder.Property(c => c.CreatedBy)
            .IsRequired()
            .HasColumnName("CreatedBy");

        // Configure index on TicketId for better query performance
        builder.HasIndex(c => c.TicketId)
            .HasDatabaseName("IX_TicketComments_TicketId");
    }
}

