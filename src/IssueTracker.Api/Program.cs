using System.Globalization;
using IssueTracker.Api.Configuration;
using DotNetEnv;
using IssueTracker.Application.Repositories;
using IssueTracker.Infrastructure.Persistence.Repositories;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture)
    .CreateBootstrapLogger();

try
{
    Log.Information("Приложение IssueTracker запускается");
    Env.NoClobber().TraversePath().Load();

    var builder = WebApplication.CreateBuilder(args);
    builder.WebHost.UseUrls("http://0.0.0.0:5002");
    builder.Services.AddApplicationDependencies(builder.Configuration);
    builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
    builder.Services.AddScoped<ISoftwareRepository, SoftwareRepository>();

    var app = builder.Build();

    await app.ApplyMigrationsAsync();
    await app.SeedDataAsync();

    app.ConfigurePipeline();
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Не удалось запустить IssueTracker");
    Environment.ExitCode = 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}