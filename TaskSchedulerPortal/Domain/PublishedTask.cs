using LiteDB;

namespace TaskSchedulerPortal.Domain;

public class PublishedTask
{
    [BsonId]
    public ObjectId Id { get; set; }

    // Display
    public string Name { get; set; } = "";
    public string? Description { get; set; }

    // What to run (existing Windows Task Scheduler task)
    // Example: \Company\TaskName1
    public string TaskPath { get; set; } = "";

    // Who can see/trigger (optional)
    // If empty/null -> visible to everyone with access to portal
    public List<string> AllowedUsers { get; set; } = new();

    public bool IsEnabled { get; set; } = true;

    // Cooldown
    public int CooldownSeconds { get; set; } = 300;

    // Success definition (admin override)
    // Default 0; can be changed per task.
    public int SuccessReturnCode { get; set; } = 0;

    // Extra safety
    public bool RequireAdminToRun { get; set; } = false;

    // Auditing
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}