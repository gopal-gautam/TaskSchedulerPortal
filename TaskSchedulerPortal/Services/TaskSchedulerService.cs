using Microsoft.Win32.TaskScheduler;

namespace TaskSchedulerPortal.Services;

public class TaskSchedulerService
{
    public (bool found, string? message) TryRunTask(string taskPath)
    {
        using var ts = new TaskService();
        var task = ts.GetTask(taskPath);
        if (task == null) return (false, $"Task not found: {taskPath}");

        try
        {
            task.Run();
            return (true, null);
        }
        catch (Exception ex)
        {
            return (true, $"Task found but failed to start: {ex.Message}");
        }
    }

    public (bool found, int? lastTaskResult, DateTime? lastRunTime, DateTime? lastCompletedTime, string? state) GetStatus(string taskPath)
    {
        using var ts = new TaskService();
        var task = ts.GetTask(taskPath);
        if (task == null) return (false, null, null, null, null);

        var info = task.LastRunTime;
        DateTime? lastCompleted = task.LastRunTime == DateTime.MinValue ? null : task.LastRunTime;

        return (true, task.LastTaskResult, task.LastRunTime, lastCompleted, task.State.ToString());
    }
}