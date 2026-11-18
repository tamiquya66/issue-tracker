namespace IssueTracker.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation(
                "Клиент прервал запрос {Method} {Path}",
                context.Request.Method,
                context.Request.Path);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Необработанное исключение при запросе {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();

            await Results.Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Внутренняя ошибка сервера",
                    detail: "Произошла непредвиденная ошибка.")
                .ExecuteAsync(context);
        }
    }
}