using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Attendance;

public class RolePermission
{
    public int RoleId { get; set; }

    [MaxLength(50)]
    public string PermissionCode { get; set; } = string.Empty;

    public Role? Role { get; set; }
    public Permission? Permission { get; set; }
}
