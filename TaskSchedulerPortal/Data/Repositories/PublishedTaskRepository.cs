using LiteDB;
using TaskSchedulerPortal.Domain;

namespace TaskSchedulerPortal.Data.Repositories;

public class PublishedTaskRepository
{
    private readonly LiteDbContext _ctx;
    private const string Col = "published_tasks";

    public PublishedTaskRepository(LiteDbContext ctx) => _ctx = ctx;

    public IEnumerable<PublishedTask> GetAll() =>
        _ctx.Collection<PublishedTask>(Col).FindAll().OrderBy(x => x.Name);

    public PublishedTask? Get(ObjectId id) =>
        _ctx.Collection<PublishedTask>(Col).FindById(id);

    public ObjectId Insert(PublishedTask task)
    {
        task.CreatedUtc = DateTime.UtcNow;
        task.UpdatedUtc = DateTime.UtcNow;
        _ctx.Collection<PublishedTask>(Col).Insert(task);
        return task.Id;
    }

    public bool Update(PublishedTask task)
    {
        task.UpdatedUtc = DateTime.UtcNow;
        return _ctx.Collection<PublishedTask>(Col).Update(task);
    }

    public bool Delete(ObjectId id) =>
        _ctx.Collection<PublishedTask>(Col).Delete(id);
}