using LiteDB;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskSchedulerPortal.Data.Repositories;
using TaskSchedulerPortal.Domain;
using TaskSchedulerPortal.Helpers;
using TaskSchedulerPortal.Web.ViewModels;


namespace TaskSchedulerPortal.Web.Controllers;

[Authorize]
[Route("admin/published-tasks")]
public class AdminPublishedTasksController : Controller
{
    private readonly PublishedTaskRepository _repo;

    public AdminPublishedTasksController(PublishedTaskRepository repo) => _repo = repo;

    [HttpGet("")]
    public IActionResult Index()
    {
        var items = _repo.GetAll().ToList();
        return View(items);
    }

    [HttpGet("create")]
    public IActionResult Create() => View(new PublishedTaskEditVm());

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(PublishedTaskEditVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var model = vm.ToModel();
        _repo.Insert(model);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{id}")]
    public IActionResult Details(string id)
    {
        if (!ObjectIdHelper.TryObjectId(id, out var oid)) return NotFound();
        var item = _repo.Get(oid);
        return item == null ? NotFound() : View(item);
    }

    [HttpGet("{id}/edit")]
    public IActionResult Edit(string id)
    {
        if (!ObjectIdHelper.TryObjectId(id, out var oid)) return NotFound();
        var item = _repo.Get(oid);
        if (item == null) return NotFound();
        return View(PublishedTaskEditVm.FromModel(item));
    }

    [HttpPost("{id}/edit")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(string id, PublishedTaskEditVm vm)
    {
        if (!ObjectIdHelper.TryObjectId(id, out var oid)) return NotFound();
        if (!ModelState.IsValid) return View(vm);

        var existing = _repo.Get(oid);
        if (existing == null) return NotFound();

        vm.ApplyTo(existing);
        _repo.Update(existing);

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost("{id}/delete")]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(string id)
    {
        if (!ObjectIdHelper.TryObjectId(id, out var oid)) return NotFound();
        _repo.Delete(oid);
        return RedirectToAction(nameof(Index));
    }
}