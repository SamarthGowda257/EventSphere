using EventSphere.EventService.Domain.Entities;
using EventSphere.EventService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.EventService.Infrastructure.Persistence;

public sealed class EventDbContext : DbContext, IUnitOfWork
{
    public EventDbContext(DbContextOptions<EventDbContext> options) : base(options) { }

    public DbSet<Event>    Events     => Set<Event>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EventDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
