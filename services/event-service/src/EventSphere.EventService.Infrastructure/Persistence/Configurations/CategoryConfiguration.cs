using EventSphere.EventService.Domain.Entities;
using EventSphere.EventService.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventSphere.EventService.Infrastructure.Persistence.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories", schema: "events");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.Icon)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.Color)
            .IsRequired()
            .HasMaxLength(10);

        // Seed data for Sprint 2
        builder.HasData(
            Category.Create(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Music", "🎵", "#EC4899"),
            Category.Create(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Sports", "⚽", "#3B82F6"),
            Category.Create(Guid.Parse("33333333-3333-3333-3333-333333333333"), "Comedy", "😂", "#F59E0B"),
            Category.Create(Guid.Parse("44444444-4444-4444-4444-444444444444"), "Technology", "💻", "#10B981"),
            Category.Create(Guid.Parse("55555555-5555-5555-5555-555555555555"), "Business", "💼", "#6366F1"),
            Category.Create(Guid.Parse("66666666-6666-6666-6666-666666666666"), "Gaming", "🎮", "#8B5CF6"),
            Category.Create(Guid.Parse("77777777-7777-7777-7777-777777777777"), "Food", "🍔", "#F43F5E"),
            Category.Create(Guid.Parse("88888888-8888-8888-8888-888888888888"), "Education", "📚", "#14B8A6"),
            Category.Create(Guid.Parse("99999999-9999-9999-9999-999999999999"), "Networking", "🤝", "#EAB308"),
            Category.Create(Guid.Parse("00000000-0000-0000-0000-000000000000"), "Workshop", "🛠️", "#F97316")
        );
    }
}
