using LiteDB;
using TaskSchedulerPortal.Domain;

namespace TaskSchedulerPortal.Data.Repositories;

public class TaskRunRepository
{
    private readonly LiteDbContext _ctx;
    private const string Col = "task_runs";

    public TaskRunRepository(LiteDbContext ctx) => _ctx = ctx;

    public IEnumerable<TaskRun> GetLatest(int take = 200) =>
        _ctx.Collection<TaskRun>(Col)
            .FindAll()
            .OrderByDescending(x => x.RequestedUtc)
            .Take(take);

    public TaskRun? Get(ObjectId id) =>
        _ctx.Collection<TaskRun>(Col).FindById(id);

    public ObjectId Insert(TaskRun run)
    {
        _ctx.Collection<TaskRun>(Col).Insert(run);
        return run.Id;
    }

    public bool Update(TaskRun run) =>
        _ctx.Collection<TaskRun>(Col).Update(run);

    public TaskRun? GetMostRecentCompletedRun(ObjectId publishedTaskId)
    {
        return _ctx.Collection<TaskRun>(Col)
            .Find(x => x.PublishedTaskId == publishedTaskId && (x.Status == TaskRunStatus.Completed || x.Status == TaskRunStatus.Failed))
            .OrderByDescending(x => x.CompletedUtc ?? DateTime.MinValue)
            .FirstOrDefault();
    }


    public TaskRun? GetLatestForTask(ObjectId publishedTaskId)
    {
        return _ctx.Collection<TaskRun>(Col)
            .Find(x => x.PublishedTaskId == publishedTaskId)
            .OrderByDescending(x => x.RequestedUtc)
            .FirstOrDefault();
    }
}