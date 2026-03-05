using LiteDB;
using Microsoft.AspNetCore.Mvc;
using TaskSchedulerPortal.Data.Repositories;
using TaskSchedulerPortal.Helpers;

namespace TaskSchedulerPortal.Web.Controllers;

public class RunsController : Controller
{
    private readonly TaskRunRepository _runs;

    public RunsController(TaskRunRepository runs) => _runs = runs;

    public IActionResult Index()
    {
        var latest = _runs.GetLatest(300).ToList();
        return View(latest);
    }

    public IActionResult Details(string id)
    {
        if (!ObjectIdHelper.TryObjectId(id, out var oid)) return NotFound();
        var run = _runs.Get(oid);
        return run == null ? NotFound() : View(run);
    }
}