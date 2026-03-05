namespace TaskSchedulerPortal.Services;

public class AuditService
{
    public string GetUserIdentity(HttpContext ctx)
    {
        // In an internal IIS Windows Auth environment, you can enable UseAuthentication + Windows.
        // For now, we use:
        // - X-User header if provided
        // - else remote identity name if present
        // - else "anonymous"
        var header = ctx.Request.Headers["X-User"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(header)) return header.Trim();

        var name = ctx.User?.Identity?.Name;
        return string.IsNullOrWhiteSpace(name) ? "anonymous" : name;
    }
}