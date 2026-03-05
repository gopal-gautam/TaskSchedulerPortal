using LiteDB;
using TaskSchedulerPortal.Domain;

namespace TaskSchedulerPortal.Data.Repositories;

public class AdminUserRepository
{
    private readonly LiteDbContext _ctx;
    private const string Col = "admin_users";

    public AdminUserRepository(LiteDbContext ctx)
    {
        _ctx = ctx;
    }

    public AdminUser? GetByUsername(string username)
    {
        return _ctx.Collection<AdminUser>(Col)
            .FindOne(x => x.Username == username);
    }

    public void Insert(AdminUser user)
    {
        _ctx.Collection<AdminUser>(Col).Insert(user);
    }

    public int Count()
    {
        return _ctx.Collection<AdminUser>(Col).Count();
    }
}