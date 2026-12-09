using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Infrastructure.Persistence;
using IssueTracker.Infrastructure.Persistence.Demo;
using IssueTracker.Infrastructure.Persistence.Repositories;
using IssueTracker.Infrastructure.Security;
using IssueTracker.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IssueTracker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISoftwareRepository, SoftwareRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IProjectInvitationRepository, ProjectInvitationRepository>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services.AddBugDemo();
    }

    public static IServiceCollection AddBugDemo(this IServiceCollection services)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<IBugProjectReader, BugProjectReader>();
        services.AddScoped<IBugRepository, BugRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<IAttachmentRepository, AttachmentRepository>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();


        return services;
    }
}
