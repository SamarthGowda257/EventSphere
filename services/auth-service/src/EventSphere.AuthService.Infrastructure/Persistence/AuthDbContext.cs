using EventSphere.AuthService.Domain.Entities;
using EventSphere.AuthService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.AuthService.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext for the Auth Service.
///
/// Design decisions:
/// 1. DbContext is Internal to Infrastructure — Application uses IUserRepository
/// 2. All entity config uses Fluent API (in Configurations/) not Data Annotations
///    Reason: Data Annotations pollute the Domain with EF knowledge
/// 3. Soft-delete filter applied via Query Filters (future feature)
/// 4. SaveChangesAsync override dispatches domain events (Outbox pattern future)
/// </summary>
public sealed class AuthDbContext : DbContext, IUnitOfWork
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all entity configurations from the Configurations/ folder
        // This is the "Convention over Configuration" approach scaled:
        // One line to load all configurations instead of modelBuilder.Entity<X>() per entity
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AuthDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
