using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Interfaces;
using SupportTicketSystem.Infrastructure.Events;
using SupportTicketSystem.Infrastructure.Persistence;
using SupportTicketSystem.Infrastructure.Repositories;
using SupportTicketSystem.Infrastructure.Seed;
using SupportTicketSystem.Infrastructure.UnitOfWork;
using SupportTicketSystem.Shared.Events;

namespace SupportTicketSystem.Infrastructure.Extensions;

/// <summary>
/// Extension methods for Infrastructure service registration
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Add Infrastructure services to the service collection
    /// </summary>
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register DbContext
        var connectionString = configuration.GetConnectionString("SupportDatabase") 
            ?? throw new InvalidOperationException("Connection string 'SupportDatabase' not found.");

        services.AddDbContext<SupportDbContext>(options =>
        {
            // Use SQL Server
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(SupportDbContext).Assembly.FullName);
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                });

            // For PostgreSQL (alternative), uncomment and comment SQL Server above:
            // options.UseNpgsql(
            //     connectionString,
            //     npgsqlOptions =>
            //     {
            //         npgsqlOptions.MigrationsAssembly(typeof(SupportDbContext).Assembly.FullName);
            //         npgsqlOptions.EnableRetryOnFailure(
            //             maxRetryCount: 5,
            //             maxRetryDelay: TimeSpan.FromSeconds(30));
            // });
        });

        // Register repositories
        services.AddScoped<ITicketRepository, TicketRepository>();

        // Register Unit of Work
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        // Register domain event dispatcher
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        // Register seeder
        services.AddScoped<SupportSeeder>();

        return services;
    }
}

