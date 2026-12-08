using IssueTracker.Api.Middleware;
using IssueTracker.Infrastructure.Persistence;
using IssueTracker.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IssueTracker.Api.Configuration;

public static class WebApplicationExtensions
{
    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        app.UseSerilogRequestLogging();

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        return app;
    }

    public static async Task ApplyMigrationsAsync(
        this WebApplication app,
        CancellationToken cancellationToken = default)
    {
        await using var scope = app.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        app.Logger.LogInformation("Проверка и применение миграций базы данных");

        await dbContext.Database.MigrateAsync(cancellationToken);

        app.Logger.LogInformation("Миграции базы данных успешно применены");
    }
    
    public static async Task SeedDataAsync(
        this WebApplication app,
        CancellationToken cancellationToken = default)
    {
        await using var scope = app.Services.CreateAsyncScope();

        /*

        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();

        app.Logger.LogInformation("Начало сидирования данных библиотеки");

        await seeder.SeedAsync(cancellationToken);

        app.Logger.LogInformation("Сидирование данных библиотеки завершено");
        
        */

    }
}