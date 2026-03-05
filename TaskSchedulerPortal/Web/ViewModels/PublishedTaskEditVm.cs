using System.ComponentModel.DataAnnotations;
using TaskSchedulerPortal.Domain;

namespace TaskSchedulerPortal.Web.ViewModels;

public class PublishedTaskEditVm
{
    [Required, StringLength(120)]
    public string Name { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }

    [Required, StringLength(300)]
    public string TaskPath { get; set; } = "";

    public bool IsEnabled { get; set; } = true;

    [Range(0, 86400)]
    public int CooldownSeconds { get; set; } = 300;

    public int SuccessReturnCode { get; set; } = 0;

    public bool RequireAdminToRun { get; set; } = false;

    // Comma separated
    public string AllowedUsersCsv { get; set; } = "";

    public PublishedTask ToModel()
    {
        return new PublishedTask
        {
            Name = Name.Trim(),
            Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
            TaskPath = TaskPath.Trim(),
            IsEnabled = IsEnabled,
            CooldownSeconds = CooldownSeconds,
            SuccessReturnCode = SuccessReturnCode,
            RequireAdminToRun = RequireAdminToRun,
            AllowedUsers = SplitUsers(AllowedUsersCsv)
        };
    }

    public void ApplyTo(PublishedTask model)
    {
        model.Name = Name.Trim();
        model.Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();
        model.TaskPath = TaskPath.Trim();
        model.IsEnabled = IsEnabled;
        model.CooldownSeconds = CooldownSeconds;
        model.SuccessReturnCode = SuccessReturnCode;
        model.RequireAdminToRun = RequireAdminToRun;
        model.AllowedUsers = SplitUsers(AllowedUsersCsv);
    }

    public static PublishedTaskEditVm FromModel(PublishedTask model)
    {
        return new PublishedTaskEditVm
        {
            Name = model.Name,
            Description = model.Description,
            TaskPath = model.TaskPath,
            IsEnabled = model.IsEnabled,
            CooldownSeconds = model.CooldownSeconds,
            SuccessReturnCode = model.SuccessReturnCode,
            RequireAdminToRun = model.RequireAdminToRun,
            AllowedUsersCsv = string.Join(", ", model.AllowedUsers)
        };
    }

    private static List<string> SplitUsers(string csv)
    {
        return csv.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}