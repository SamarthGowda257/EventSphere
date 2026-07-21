using EventSphere.EventService.Domain.Interfaces;
using EventSphere.EventService.Infrastructure.Persistence;
using EventSphere.EventService.Infrastructure.Persistence.Repositories;
using EventSphere.EventService.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventSphere.EventService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Event Database Connection
        services.AddDbContext<EventDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<EventDbContext>());

        // Storage Service
        services.AddSingleton<IImageStorageService, MockImageStorageService>();

        return services;
    }
}
