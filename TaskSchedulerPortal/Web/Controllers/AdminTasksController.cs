using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskSchedulerPortal.Services;
using TaskSchedulerPortal.Data.Repositories;
using TaskSchedulerPortal.Domain;

namespace TaskSchedulerPortal.Web.Controllers;

[Authorize]
[Route("admin/tasks")]
public class AdminTasksController : Controller
{
    private readonly TaskDiscoveryService _tasks;
    private readonly PublishedTaskRepository _published;

    public AdminTasksController(
        TaskDiscoveryService tasks,
        PublishedTaskRepository published)
    {
        _tasks = tasks;
        _published = published;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        var list = _tasks.GetAllTasks();
        return View(list);
    }

    [HttpPost("publish")]
    public IActionResult Publish(string path)
    {
        _published.Insert(new PublishedTask
        {
            Name = Path.GetFileName(path),
            TaskPath = path,
            CooldownSeconds = 300
        });

        return RedirectToAction("Index");
    }

    [HttpPost("unpublish")]
    public IActionResult Unpublish(string path)
    {
        var task = _published.GetAll()
            .FirstOrDefault(x => x.TaskPath == path);

        if (task != null)
            _published.Delete(task.Id);

        return RedirectToAction("Index");
    }
}