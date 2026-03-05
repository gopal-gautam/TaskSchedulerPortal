using TaskSchedulerPortal.Data.Repositories;
using TaskSchedulerPortal.Domain;

namespace TaskSchedulerPortal.Services;

public class CooldownService
{
    private readonly TaskRunRepository _runs;

    public CooldownService(TaskRunRepository runs) => _runs = runs;

    public (bool allowed, TimeSpan? remaining, DateTime? lastCompletedUtc) CanRun(PublishedTask task)
    {
        if (task.CooldownSeconds <= 0) return (true, null, null);

        var last = _runs.GetLatestForTask(task.Id);
        if (last?.CompletedUtc == null) return (true, null, null);

        var elapsed = DateTime.UtcNow - last.CompletedUtc.Value;
        var cd = TimeSpan.FromSeconds(task.CooldownSeconds);

        if (elapsed >= cd) return (true, null, last.CompletedUtc.Value);

        return (false, cd - elapsed, last.CompletedUtc.Value);
    }
}