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
    builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
    builder.Services.AddScoped<ISoftwareRepository, SoftwareRepository>();
    var bugsOnly = builder.Environment.IsDevelopment()
                   && builder.Configuration.GetValue<bool>("BugsDemo:SkipDatabase");

    builder.WebHost.UseUrls(bugsOnly ? "http://127.0.0.1:5002" : "http://0.0.0.0:5002");
    builder.Services.AddApplicationDependencies(builder.Configuration, bugsOnly);

    var app = builder.Build();

    if (!bugsOnly)
    {
        await app.ApplyMigrationsAsync();
        await app.SeedDataAsync();
    }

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
