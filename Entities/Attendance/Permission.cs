using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Attendance;

public class Permission
{
    [MaxLength(50)]
    public string PermissionCode { get; set; } = string.Empty;

    [MaxLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>UI group: Attendance, Security, Employees, Roster, IT Staffing.</summary>
    [MaxLength(40)]
    public string ModuleGroup { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
