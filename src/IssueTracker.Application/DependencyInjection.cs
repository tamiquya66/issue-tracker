using FluentValidation;
using IssueTracker.Shared.Abstractions;
using IssueTracker.Shared.Decorators;
using IssueTracker.Shared.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace IssueTracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddValidatorsFromAssembly(assembly);

        services.Scan(scan => scan.FromAssemblies(assembly)
            .AddClasses(classes => classes.AssignableToAny(
                typeof(ICommandHandler<,>),
                typeof(IQueryHandler<,>)))
            .AsSelfWithInterfaces()
            .WithScopedLifetime());

        services.AddScoped(typeof(ValidationExecutor<>));

        services.TryDecorate(
            typeof(ICommandHandler<,>),
            typeof(CommandValidationDecorator<,>));

        services.TryDecorate(
            typeof(IQueryHandler<,>),
            typeof(QueryValidationDecorator<,>));

        return services;
    }
}
