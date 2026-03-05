using LiteDB;

namespace TaskSchedulerPortal.Domain;

public class TaskRun
{
    [BsonId]
    public ObjectId Id { get; set; }

    public ObjectId PublishedTaskId { get; set; }
    public string PublishedTaskName { get; set; } = "";
    public string TaskPath { get; set; } = "";

    public string TriggeredBy { get; set; } = ""; // Windows user or supplied identity
    public string TriggerSource { get; set; } = "web"; // web / api

    public TaskRunStatus Status { get; set; } = TaskRunStatus.Pending;

    public DateTime RequestedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? StartedUtc { get; set; }
    public DateTime? CompletedUtc { get; set; }

    // Scheduler results
    public int? LastTaskResult { get; set; } // Task Scheduler "LastTaskResult" (often HRESULT-ish)
    public int? MappedExitCode { get; set; } // if you decide to normalize
    public bool? WasSuccessByPolicy { get; set; }

    public string? Message { get; set; }
}