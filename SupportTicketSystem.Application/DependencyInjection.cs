using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SupportTicketSystem.Application.Behaviors;
using SupportTicketSystem.Application.Commands.CreateTicket;
using SupportTicketSystem.Application.Mapping;
using SupportTicketSystem.Application.Validators;

namespace SupportTicketSystem.Application;

/// <summary>
/// Dependency injection configuration for Application layer
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Add MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        // Add AutoMapper
        services.AddAutoMapper(typeof(ApplicationMappingProfile).Assembly);

        // Add FluentValidation
        services.AddValidatorsFromAssembly(typeof(CreateTicketValidator).Assembly);

        // Add MediatR pipeline behaviors
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}

