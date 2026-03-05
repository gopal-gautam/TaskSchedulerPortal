namespace TaskSchedulerPortal.Domain;

public class WindowsTaskInfo
{
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";

    public string State { get; set; } = "";

    public DateTime? LastRun { get; set; }

    public TimeSpan? Duration { get; set; }

    public int LastResult { get; set; }

    public bool IsPublished { get; set; }

    public int? CooldownSeconds { get; set; }

    public TimeSpan? CooldownRemaining { get; set; }

}