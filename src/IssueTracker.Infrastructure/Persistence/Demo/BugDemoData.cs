using IssueTracker.Application.Bugs;
using IssueTracker.Application.Projects;
using IssueTracker.Domain.Users;

namespace IssueTracker.Infrastructure.Persistence.Demo;

internal static class BugDemoData
{
    internal static readonly Guid ProjectId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    internal static readonly Guid SoftwareId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    internal static readonly Guid VersionId = Guid.Parse("30000000-0000-0000-0000-000000000001");
    internal static readonly Guid FixedVersionId = Guid.Parse("30000000-0000-0000-0000-000000000002");
    internal static readonly UserId TesterId = UserId.Create(Guid.Parse("40000000-0000-0000-0000-000000000001")).Value;
    internal static readonly UserId DeveloperId = UserId.Create(Guid.Parse("40000000-0000-0000-0000-000000000002")).Value;
    internal static readonly UserId ManagerId = UserId.Create(Guid.Parse("40000000-0000-0000-0000-000000000003")).Value;
    internal static readonly UserId SecondTesterId = UserId.Create(Guid.Parse("40000000-0000-0000-0000-000000000004")).Value;
    internal static readonly ProjectData Project = new(ProjectId, "To-do сайт", "TODO", "Демонстрационный проект");

    internal static IReadOnlyList<BugData> Seed(DateTimeOffset now)
    {
        var plan = new BugPlanData(
            "HIGH", DateOnly.FromDateTime(now.UtcDateTime), DateOnly.FromDateTime(now.UtcDateTime.AddDays(5)),
            FixedVersionId, "Влияет на изменение задач");
        var fix = new BugFixAttemptData(
            Guid.Parse("60000000-0000-0000-0000-000000000001"), DeveloperId, FixedVersionId,
            "Проверка формы перед сохранением", [], now.AddHours(-2));
        return
        [
            NewBug(1, "Не сохраняется дедлайн задачи", now.AddHours(-8)),
            NewBug(2, "Список задач не обновляется после приглашения", now.AddDays(-2)) with
            {
                Status = BugStatus.Planned,
                Plan = plan
            },
            NewBug(3, "Кнопка «Сохранить» активна при пустой форме", now.AddDays(-3)) with
            {
                Status = BugStatus.Fixed,
                Plan = plan,
                AssigneeId = DeveloperId,
                CurrentFixAttempt = fix
            },
            NewBug(4, "Сбивается порядок после сортировки", now.AddDays(-4)) with
            {
                Status = BugStatus.Closed,
                AssigneeId = DeveloperId
            },
            NewBug(5, "Рамка поля меняет цвет при фокусе", now.AddDays(-5)) with
            {
                Status = BugStatus.Rejected
            }
        ];
    }

    private static BugData NewBug(int number, string title, DateTimeOffset createdAt) =>
        new(Guid.Parse($"50000000-0000-0000-0000-{number:D12}"), ProjectId, number, $"TODO-{number}",
            TesterId, createdAt, new BugReportData(title, "Ошибка при работе со списком задач", SoftwareId, VersionId,
                "Браузер", Array.AsReadOnly<string>(["Открыть список задач", "Изменить одну из задач"]),
                "Список показывает сохранённые данные", "На экране остаются старые данные", "MAJOR"));
}
