using LiteDB;
using Microsoft.AspNetCore.Mvc;
using TaskSchedulerPortal.Helpers;
using TaskSchedulerPortal.Services;

namespace TaskSchedulerPortal.Web.Controllers;

[ApiController]
[Route("api")]
public class ApiController : ControllerBase
{
    private readonly ExecutionService _exec;
    private readonly AuditService _audit;

    public ApiController(ExecutionService exec, AuditService audit)
    {
        _exec = exec;
        _audit = audit;
    }

    // Trigger from web (no admin required unless task says so)
    // POST /api/trigger/{publishedTaskId}
    [HttpPost("trigger/{publishedTaskId}")]
    public IActionResult Trigger(string publishedTaskId)
    {
        if (!ObjectIdHelper.TryObjectId(publishedTaskId, out var oid))
            return BadRequest("Invalid publishedTaskId.");

        var triggeredBy = _audit.GetUserIdentity(HttpContext);
        var isAdmin = (HttpContext.Items["IsAdmin"] as bool?) == true;

        var run = _exec.Trigger(oid, triggeredBy, "api", isAdmin);
        return Ok(new
        {
            runId = run.Id.ToString(),
            run.Status,
            run.Message,
            run.LastTaskResult,
            run.WasSuccessByPolicy,
            run.RequestedUtc
        });
    }

    // Admin-only endpoint example
    // GET /api/admin/ping
    [HttpGet("admin/ping")]
    public IActionResult AdminPing() => Ok(new { ok = true, admin = true });
}