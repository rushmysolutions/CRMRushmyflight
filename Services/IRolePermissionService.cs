using RushMyBookings.Crm.ViewModels.Attendance;

namespace RushMyBookings.Crm.Services;

public interface IRolePermissionService
{
    Task<IReadOnlyList<string>> GetPermissionCodesForRoleAsync(string roleCode);
    Task<RolePermissionEditViewModel?> GetEditModelAsync(int roleId);
    Task<(bool Ok, string Message)> SaveRolePermissionsAsync(int roleId, IEnumerable<string> permissionCodes);
    Task<IReadOnlyList<RoleOption>> GetRolesAsync();
}
