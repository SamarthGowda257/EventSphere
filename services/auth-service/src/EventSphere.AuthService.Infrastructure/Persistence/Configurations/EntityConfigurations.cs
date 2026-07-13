using EventSphere.AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventSphere.AuthService.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core Fluent API configuration for the User entity.
///
/// Why Fluent API instead of Data Annotations on the entity?
/// - Data Annotations [Table], [Column], [MaxLength] etc. are INFRASTRUCTURE knowledge
/// - They must not contaminate the Domain layer
/// - Fluent API keeps this concern in Infrastructure where it belongs
///
/// This is the adapter that maps our clean domain model to the SQL schema.
/// </summary>
public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", schema: "auth");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .ValueGeneratedNever();  // We set ID in the domain, not the DB

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(254)
            .IsUnicode(false);

        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("IX_Users_Email");

        builder.Property(u => u.FirstName)
            .HasMaxLength(100)
            .HasDefaultValue("");

        builder.Property(u => u.LastName)
            .HasMaxLength(100)
            .HasDefaultValue("");

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(u => u.Role)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);

        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(u => u.IsEmailVerified)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(u => u.CreatedAt)
            .IsRequired();

        builder.Property(u => u.FailedLoginAttempts)
            .IsRequired()
            .HasDefaultValue(0);

        // Owned collection — RefreshTokens are part of the User aggregate
        builder.HasMany(u => u.RefreshTokens)
            .WithOne()
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);  // Delete user → delete all their tokens
    }
}

/// <summary>
/// EF Core Fluent API configuration for the RefreshToken entity.
/// </summary>
public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens", schema: "auth");

        builder.HasKey(rt => rt.Id);
        builder.Property(rt => rt.Id).ValueGeneratedNever();

        builder.Property(rt => rt.TokenHash)
            .IsRequired()
            .HasMaxLength(500)
            .IsUnicode(false);

        // Index on hash for O(1) refresh token lookups
        builder.HasIndex(rt => rt.TokenHash)
            .IsUnique()
            .HasDatabaseName("IX_RefreshTokens_TokenHash");

        // Composite index for finding active tokens by user
        builder.HasIndex(rt => new { rt.UserId, rt.IsRevoked, rt.ExpiresAt })
            .HasDatabaseName("IX_RefreshTokens_UserId_Active");

        builder.Property(rt => rt.CreatedByIp)
            .HasMaxLength(45)   // IPv6 max length
            .IsUnicode(false);

        builder.Property(rt => rt.UserAgent)
            .HasMaxLength(500);

        builder.Property(rt => rt.RevokedReason)
            .HasMaxLength(200);

        builder.Property(rt => rt.ReplacedByTokenHash)
            .HasMaxLength(500)
            .IsUnicode(false);
    }
}
