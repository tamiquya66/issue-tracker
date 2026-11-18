using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

var scenario = args.Length > 0
    ? args[0].ToLowerInvariant()
    : string.Empty;

var validScenarios = new[]
{
    "loan",
    "limit",
    "reservation",
    "return",
    "cancel"
};

var expectedArgs = scenario == "limit" ? 3 : 2;

if (!validScenarios.Contains(scenario) ||
    args.Length != expectedArgs)
{
    Console.WriteLine(
        "Использование:\n" +
        "  loan GUID_КНИГИ\n" +
        "  limit GUID_КНИГИ_1 GUID_КНИГИ_2\n" +
        "  reservation GUID_КНИГИ\n" +
        "  return GUID_ВЫДАЧИ\n" +
        "  cancel GUID_БРОНИ");

    Environment.ExitCode = 2;
    return;
}

if (!Guid.TryParse(args[1], out var firstId) ||
    firstId == Guid.Empty)
{
    Console.WriteLine("Некорректный первый GUID");
    Environment.ExitCode = 2;
    return;
}

var secondId = firstId;

if (scenario == "limit" &&
    (!Guid.TryParse(args[2], out secondId) ||
     secondId == Guid.Empty ||
     secondId == firstId))
{
    Console.WriteLine("Укажи GUID двух разных книг");
    Environment.ExitCode = 2;
    return;
}

// Читаем конфигурацию из локального JSON.
var settingsPath = Path.Combine(
    AppContext.BaseDirectory,
    "settings.local.json");

if (!File.Exists(settingsPath))
{
    Console.WriteLine(
        $"Не найден файл настроек: {settingsPath}");

    Environment.ExitCode = 2;
    return;
}

var jsonOptions = new JsonSerializerOptions(
    JsonSerializerDefaults.Web);

var settings = JsonSerializer.Deserialize<ToolSettings>(
    await File.ReadAllTextAsync(settingsPath),
    jsonOptions);

if (settings is null ||
    string.IsNullOrWhiteSpace(settings.BaseUrl) ||
    settings.Reader1 is null ||
    settings.Reader2 is null)
{
    throw new InvalidOperationException(
        "Файл settings.local.json заполнен некорректно");
}

using var client = new HttpClient
{
    BaseAddress = new Uri(
        settings.BaseUrl.TrimEnd('/') + "/"),
    Timeout = TimeSpan.FromSeconds(45)
};

// Авторизация тестового читателя.
async Task<string> LoginAsync(TestReader reader)
{
    using var response = await client.PostAsJsonAsync(
        "api/auth/login",
        reader);

    if (!response.IsSuccessStatusCode)
    {
        throw new InvalidOperationException(
            $"Не удалось авторизовать {reader.Email}. " +
            $"HTTP {(int)response.StatusCode}");
    }

    var result = await response.Content
        .ReadFromJsonAsync<LoginResult>(jsonOptions);

    if (string.IsNullOrWhiteSpace(result?.Token))
    {
        throw new InvalidOperationException(
            "API не вернул JWT");
    }

    return result.Token;
}

Console.WriteLine("Авторизация тестовых пользователей...");

var token1 = await LoginAsync(settings.Reader1);

// Для проверки последнего экземпляра нужны два читателя.
// Для остальных сценариев используется один читатель.
var token2 = scenario == "loan"
    ? await LoginAsync(settings.Reader2)
    : token1;

// Общий сигнал запуска обоих запросов.
var start = new TaskCompletionSource<bool>(
    TaskCreationOptions.RunContinuationsAsynchronously);

async Task<CheckResult> SendAsync(
    string token,
    Guid id)
{
    await start.Task;

    var method = scenario == "cancel"
        ? HttpMethod.Delete
        : HttpMethod.Post;

    var route = scenario switch
    {
        "loan" or "limit" => "api/loans",
        "reservation" => "api/reservations",
        "return" => $"api/loans/{id}/return",
        "cancel" => $"api/reservations/{id}",
        _ => throw new InvalidOperationException()
    };

    using var request = new HttpRequestMessage(
        method,
        route);

    request.Headers.Authorization =
        new AuthenticationHeaderValue("Bearer", token);

    if (scenario is "loan" or "limit" or "reservation")
    {
        request.Content = JsonContent.Create(
            new { book_id = id });
    }

    using var response = await client.SendAsync(request);

    var body = await response.Content
        .ReadAsStringAsync();

    return new CheckResult(
        (int)response.StatusCode,
        body);
}

Console.WriteLine($"Сценарий: {scenario}");
Console.WriteLine("Отправляем два запроса...");

var firstTask = SendAsync(token1, firstId);
var secondTask = SendAsync(token2, secondId);

// Оба запроса начинают выполнение по одному сигналу.
start.SetResult(true);

var results = await Task.WhenAll(
    firstTask,
    secondTask);

for (var i = 0; i < results.Length; i++)
{
    Console.WriteLine();
    Console.WriteLine(
        $"Запрос {i + 1}: HTTP {results[i].Status}");

    Console.WriteLine(results[i].Body);
}

var statuses = results
    .Select(x => x.Status)
    .OrderBy(x => x)
    .ToArray();

var success = statuses.SequenceEqual(
    new[] { 200, 409 });

Console.WriteLine();
Console.WriteLine(
    success
        ? "PASS — один запрос успешен, второй отклонён."
        : "FAIL — результат не соответствует ожиданию.");

if (!success)
{
    Environment.ExitCode = 1;
}

internal sealed record ToolSettings(
    string BaseUrl,
    TestReader Reader1,
    TestReader Reader2);

internal sealed record TestReader(
    string Email,
    string Password);

internal sealed record LoginResult(string Token);

internal sealed record CheckResult(
    int Status,
    string Body);
