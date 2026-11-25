namespace RushMyBookings.Crm.ViewModels.Attendance;

public class RolePermissionEditViewModel
{
    public int RoleId { get; set; }
    public string RoleCode { get; set; } = string.Empty;
    public string RoleDisplayName { get; set; } = string.Empty;
    public bool IsSystemAdministrator { get; set; }

    public IReadOnlyList<RoleOption> Roles { get; set; } = [];
    public IReadOnlyList<PermissionModuleGroupViewModel> Groups { get; set; } = [];
}

public class PermissionModuleGroupViewModel
{
    public string ModuleGroup { get; set; } = string.Empty;
    public IReadOnlyList<PermissionCheckItem> Items { get; set; } = [];
}

public class PermissionCheckItem
{
    public string PermissionCode { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool IsGranted { get; set; }
}
