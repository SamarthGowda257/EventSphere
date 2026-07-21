using EventSphere.EventService.Domain.Entities;
using EventSphere.EventService.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventSphere.EventService.Infrastructure.Persistence.Configurations;

public sealed class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("Events", schema: "events");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(5000);

        builder.Property(e => e.Venue)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(e => e.City)
            .IsRequired()
            .HasMaxLength(100);

        // Price stored with fixed precision
        builder.Property(e => e.Price)
            .HasColumnType("decimal(18,2)");

        builder.Property(e => e.ImageUrl)
            .HasMaxLength(2048);

        // Store enum as string for readability
        builder.Property(e => e.Status)
            .HasConversion(
                v => v.ToString(),
                v => (EventStatus)Enum.Parse(typeof(EventStatus), v))
            .HasMaxLength(20)
            .IsUnicode(false);

        // Indexes for fast searching and filtering
        builder.HasIndex(e => e.CategoryId);
        builder.HasIndex(e => e.City);
        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => e.StartTime);
        builder.HasIndex(e => e.OrganizerId);
        builder.HasIndex(e => e.IsFeatured);

        // Relationship
        builder.HasOne(e => e.Category)
            .WithMany()
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
