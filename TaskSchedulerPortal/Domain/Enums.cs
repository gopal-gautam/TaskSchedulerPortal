namespace TaskSchedulerPortal.Domain;

public enum TaskRunStatus
{
    Pending = 0,
    Started = 1,
    Completed = 2,
    Failed = 3,
    BlockedByCooldown = 4,
    NotFound = 5
}