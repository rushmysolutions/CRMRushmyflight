using Microsoft.EntityFrameworkCore;
using RushMyBookings.Crm.Data;
using RushMyBookings.Crm.Entities.Attendance;
using RushMyBookings.Crm.ViewModels.Attendance;

namespace RushMyBookings.Crm.Services;

public class RolePermissionService(AttendanceDbContext db) : IRolePermissionService
{
    public async Task<IReadOnlyList<string>> GetPermissionCodesForRoleAsync(string roleCode)
    {
        if (string.IsNullOrWhiteSpace(roleCode))
            return [];

        // SysAdmin always has every permission in the catalog
        if (string.Equals(roleCode, AttendanceRoles.SystemAdministrator, StringComparison.OrdinalIgnoreCase))
        {
            return await db.Permissions.AsNoTracking()
                .Select(p => p.PermissionCode)
                .ToListAsync();
        }

        var roleId = await db.Roles.AsNoTracking()
            .Where(r => r.Code == roleCode)
            .Select(r => (int?)r.RoleId)
            .FirstOrDefaultAsync();

        if (roleId is null)
            return [];

        return await db.RolePermissions.AsNoTracking()
            .Where(rp => rp.RoleId == roleId.Value)
            .Select(rp => rp.PermissionCode)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<RoleOption>> GetRolesAsync()
    {
        return await db.Roles.AsNoTracking()
            .Where(r => r.IsActive)
            .OrderBy(r => r.SortOrder)
            .ThenBy(r => r.DisplayName)
            .Select(r => new RoleOption
            {
                RoleId = r.RoleId,
                Code = r.Code,
                DisplayName = r.DisplayName
            })
            .ToListAsync();
    }

    public async Task<RolePermissionEditViewModel?> GetEditModelAsync(int roleId)
    {
        var role = await db.Roles.AsNoTracking()
            .FirstOrDefaultAsync(r => r.RoleId == roleId);

        if (role is null)
            return null;

        var isSysAdmin = string.Equals(
            role.Code, AttendanceRoles.SystemAdministrator, StringComparison.OrdinalIgnoreCase);

        var granted = isSysAdmin
            ? await db.Permissions.AsNoTracking().Select(p => p.PermissionCode).ToListAsync()
            : await db.RolePermissions.AsNoTracking()
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissionCode)
                .ToListAsync();

        var grantedSet = granted.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var permissions = await db.Permissions.AsNoTracking()
            .OrderBy(p => p.ModuleGroup)
            .ThenBy(p => p.SortOrder)
            .ToListAsync();

        var groups = permissions
            .GroupBy(p => p.ModuleGroup)
            .Select(g => new PermissionModuleGroupViewModel
            {
                ModuleGroup = g.Key,
                Items = g.Select(p => new PermissionCheckItem
                {
                    PermissionCode = p.PermissionCode,
                    DisplayName = p.DisplayName,
                    IsGranted = grantedSet.Contains(p.PermissionCode)
                }).ToList()
            })
            .ToList();

        return new RolePermissionEditViewModel
        {
            RoleId = role.RoleId,
            RoleCode = role.Code,
            RoleDisplayName = role.DisplayName,
            IsSystemAdministrator = isSysAdmin,
            Roles = await GetRolesAsync(),
            Groups = groups
        };
    }

    public async Task<(bool Ok, string Message)> SaveRolePermissionsAsync(
        int roleId,
        IEnumerable<string> permissionCodes)
    {
        var role = await db.Roles.FirstOrDefaultAsync(r => r.RoleId == roleId);
        if (role is null)
            return (false, "Role not found.");

        if (string.Equals(role.Code, AttendanceRoles.SystemAdministrator, StringComparison.OrdinalIgnoreCase))
            return (false, "System Administrator always has all permissions and cannot be changed.");

        var allowed = await db.Permissions.AsNoTracking()
            .Select(p => p.PermissionCode)
            .ToListAsync();

        var allowedSet = allowed.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var selected = permissionCodes
            .Where(c => !string.IsNullOrWhiteSpace(c) && allowedSet.Contains(c.Trim()))
            .Select(c => c.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var existing = await db.RolePermissions
            .Where(rp => rp.RoleId == roleId)
            .ToListAsync();

        db.RolePermissions.RemoveRange(existing);

        foreach (var code in selected)
        {
            db.RolePermissions.Add(new RolePermission
            {
                RoleId = roleId,
                PermissionCode = code
            });
        }

        await db.SaveChangesAsync();
        return (true, "Permissions saved. Users with this role should sign out and sign in again.");
    }
}
