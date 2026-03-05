using LiteDB;
using Microsoft.Extensions.Configuration;

namespace TaskSchedulerPortal.Data;

public class LiteDbContext : IDisposable
{
    private readonly LiteDatabase _db;

    public LiteDbContext(IConfiguration config)
    {
        var dbPath = config["App:DatabasePath"] ?? "App_Data/taskportal.db";
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath) ?? "App_Data");

        _db = new LiteDatabase(dbPath);

        // Indexes
        var published = _db.GetCollection("published_tasks");
        published.EnsureIndex("TaskPath");

        var runs = _db.GetCollection("task_runs");
        runs.EnsureIndex("PublishedTaskId");
        runs.EnsureIndex("RequestedUtc");
    }

    public ILiteCollection<T> Collection<T>(string name) => _db.GetCollection<T>(name);

    public void Dispose() => _db.Dispose();
}