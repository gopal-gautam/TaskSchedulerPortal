using Microsoft.Win32.TaskScheduler;
using TaskSchedulerPortal.Data.Repositories;
using TaskSchedulerPortal.Domain;
using Microsoft.Extensions.Options;
using TaskSchedulerPortal.Config;

namespace TaskSchedulerPortal.Services;

public class TaskDiscoveryService
{
    private readonly PublishedTaskRepository _published;
    private readonly TaskRunRepository _runs;
    private readonly TaskSchedulerOptions _options;


    public TaskDiscoveryService(
        PublishedTaskRepository published,
        TaskRunRepository runs,
        IOptions<TaskSchedulerOptions> options)
    {
        _published = published;
        _runs = runs;
        _options = options.Value;
    }

    public List<WindowsTaskInfo> GetAllTasks()
    {
        var result = new List<WindowsTaskInfo>();

        using var ts = new TaskService();

        var published = _published.GetAll().ToList();

        foreach (var task in ts.AllTasks)
        {
            var path = task.Path;

            // Filter folders
            if (_options.AllowedFolders.Any())
            {
                bool allowed = _options.AllowedFolders
                    .Any(folder => path.StartsWith(folder, StringComparison.OrdinalIgnoreCase));

                if (!allowed)
                    continue;
            }

            var pub = published.FirstOrDefault(x => x.TaskPath == path);

            TimeSpan? cooldownRemaining = null;

            if (pub != null)
            {
                var lastRun = _runs.GetLatestForTask(pub.Id);

                if (lastRun != null && pub.CooldownSeconds > 0)
                {
                    var elapsed = DateTime.UtcNow - lastRun.RequestedUtc;
                    var cooldown = TimeSpan.FromSeconds(pub.CooldownSeconds);

                    if (elapsed < cooldown)
                        cooldownRemaining = cooldown - elapsed;
                }
            }

            result.Add(new WindowsTaskInfo
            {
                Name = task.Name,
                Path = path,
                State = task.State.ToString(),
                LastRun = task.LastRunTime == DateTime.MinValue ? null : task.LastRunTime,
                LastResult = task.LastTaskResult,
                IsPublished = pub != null,
                CooldownSeconds = pub?.CooldownSeconds,
                CooldownRemaining = cooldownRemaining
            });
        }

        return result.OrderBy(x => x.Path).ToList();
    }
}