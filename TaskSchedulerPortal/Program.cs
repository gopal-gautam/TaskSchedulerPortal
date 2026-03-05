using Microsoft.AspNetCore.Authentication.Cookies;
using TaskSchedulerPortal.Config;
using TaskSchedulerPortal.Data;
using TaskSchedulerPortal.Data.Repositories;
using TaskSchedulerPortal.Domain;
using TaskSchedulerPortal.Services;
//using TaskSchedulerPortal.Web.Auth;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

//builder.Services.Configure<AdminAuthOptions>(builder.Configuration.GetSection("App"));

builder.Services.AddSingleton<LiteDbContext>();
builder.Services.AddSingleton<PublishedTaskRepository>();
builder.Services.AddSingleton<TaskRunRepository>();

builder.Services.AddSingleton<CooldownService>();
builder.Services.AddSingleton<TaskSchedulerService>();
builder.Services.AddSingleton<ExecutionService>();
builder.Services.AddSingleton<AuditService>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/admin/login";
        options.AccessDeniedPath = "/admin/login";
    });

builder.Services.AddAuthorization();
builder.Services.AddSession();

builder.Services.AddSingleton<TaskDiscoveryService>();

builder.Services.Configure<TaskSchedulerOptions>(
    builder.Configuration.GetSection("TaskScheduler"));

var argsList = args.ToList();

if (argsList.Count > 0 && argsList[0] == "create-admin")
{
    if (argsList.Count < 3)
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("dotnet run -- create-admin <username> <password>");
        return;
    }

    var username = argsList[1];
    var password = argsList[2];

    var config = builder.Configuration;

    var db = new LiteDbContext(config);
    var repo = new AdminUserRepository(db);
    var passwordSvc = new PasswordService();

    if (repo.GetByUsername(username) != null)
    {
        Console.WriteLine("Admin already exists.");
        return;
    }

    repo.Insert(new AdminUser
    {
        Username = username,
        PasswordHash = passwordSvc.HashPassword(password)
    });

    Console.WriteLine($"Admin user '{username}' created successfully.");

    return;
}


builder.Services.AddSingleton<AdminUserRepository>();
builder.Services.AddSingleton<PasswordService>();

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");





app.Run();