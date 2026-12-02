using System.Globalization;
using IssueTracker.Api.Configuration;
using DotNetEnv;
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
    builder.WebHost.UseUrls(builder.Configuration["urls"] ?? "http://0.0.0.0:5000");
    builder.Services.AddApplicationDependencies(builder.Configuration);

    var app = builder.Build();

    await app.ApplyMigrationsAsync();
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
