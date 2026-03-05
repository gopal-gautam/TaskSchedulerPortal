using LiteDB;
using TaskSchedulerPortal.Data.Repositories;
using TaskSchedulerPortal.Domain;

namespace TaskSchedulerPortal.Services;

public class ExecutionService
{
    private readonly PublishedTaskRepository _tasks;
    private readonly TaskRunRepository _runs;
    private readonly CooldownService _cooldown;
    private readonly TaskSchedulerService _scheduler;

    public ExecutionService(
        PublishedTaskRepository tasks,
        TaskRunRepository runs,
        CooldownService cooldown,
        TaskSchedulerService scheduler)
    {
        _tasks = tasks;
        _runs = runs;
        _cooldown = cooldown;
        _scheduler = scheduler;
    }

    public TaskRun Trigger(ObjectId publishedTaskId, string triggeredBy, string source, bool isAdmin)
    {
        var task = _tasks.Get(publishedTaskId);
        if (task == null)
        {
            var nf = new TaskRun
            {
                PublishedTaskId = publishedTaskId,
                PublishedTaskName = "(unknown)",
                TaskPath = "(unknown)",
                TriggeredBy = triggeredBy,
                TriggerSource = source,
                Status = TaskRunStatus.NotFound,
                Message = "Published task not found"
            };
            _runs.Insert(nf);
            return nf;
        }

        if (!task.IsEnabled)
        {
            var disabled = NewRun(task, triggeredBy, source, TaskRunStatus.Failed, "Task is disabled");
            _runs.Insert(disabled);
            return disabled;
        }

        if (task.RequireAdminToRun && !isAdmin)
        {
            var denied = NewRun(task, triggeredBy, source, TaskRunStatus.Failed, "Admin required to run this task");
            _runs.Insert(denied);
            return denied;
        }

        var (allowed, remaining, lastCompletedUtc) = _cooldown.CanRun(task);
        if (!allowed)
        {
            var blocked = NewRun(task, triggeredBy, source, TaskRunStatus.BlockedByCooldown,
                $"Cooldown active. Remaining: {remaining}. Last completed: {lastCompletedUtc:O}");
            _runs.Insert(blocked);
            return blocked;
        }

        var run = NewRun(task, triggeredBy, source, TaskRunStatus.Started, "Starting task...");
        run.StartedUtc = DateTime.UtcNow;
        _runs.Insert(run);

        var (found, msg) = _scheduler.TryRunTask(task.TaskPath);
        if (!found)
        {
            run.Status = TaskRunStatus.NotFound;
            run.CompletedUtc = DateTime.UtcNow;
            run.Message = msg;
            _runs.Update(run);
            return run;
        }

        // We started the task. In Task Scheduler we don't get immediate "exit code" reliably.
        // We record "Started" then mark "Completed" with current LastTaskResult snapshot.
        // (You can also add a background poller later.)
        var (sf, lastTaskResult, _, _, _) = _scheduler.GetStatus(task.TaskPath);

        run.LastTaskResult = lastTaskResult;
        run.CompletedUtc = DateTime.UtcNow;

        // "Success policy": treat LastTaskResult == SuccessReturnCode as success (default 0).
        // This matches our earlier rule: admin defines what return code counts as success.
        run.WasSuccessByPolicy = (lastTaskResult != null && lastTaskResult.Value == task.SuccessReturnCode);

        run.Status = run.WasSuccessByPolicy == true ? TaskRunStatus.Completed : TaskRunStatus.Failed;
        run.Message = msg ?? (run.WasSuccessByPolicy == true
            ? $"Triggered successfully. LastTaskResult={lastTaskResult}"
            : $"Triggered, but success policy not met. LastTaskResult={lastTaskResult}, expected={task.SuccessReturnCode}");

        _runs.Update(run);
        return run;
    }

    private static TaskRun NewRun(PublishedTask task, string triggeredBy, string source, TaskRunStatus status, string message) =>
        new()
        {
            PublishedTaskId = task.Id,
            PublishedTaskName = task.Name,
            TaskPath = task.TaskPath,
            TriggeredBy = triggeredBy,
            TriggerSource = source,
            Status = status,
            RequestedUtc = DateTime.UtcNow,
            Message = message
        };
}