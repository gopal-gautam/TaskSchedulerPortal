using Microsoft.AspNetCore.Mvc;
using TaskSchedulerPortal.Data.Repositories;

namespace TaskSchedulerPortal.Web.Controllers;

public class HomeController : Controller
{
    private readonly PublishedTaskRepository _tasks;

    public HomeController(PublishedTaskRepository tasks) => _tasks = tasks;

    public IActionResult Index()
    {
        var list = _tasks.GetAll().Where(x => x.IsEnabled).ToList();
        return View(list);
    }
}