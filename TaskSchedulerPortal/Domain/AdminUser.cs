using LiteDB;

namespace TaskSchedulerPortal.Domain;

public class AdminUser
{
    [BsonId]
    public ObjectId Id { get; set; }

    public string Username { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public bool IsEnabled { get; set; } = true;
}