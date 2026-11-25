using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RushMyBookings.Crm.Helpers;
using RushMyBookings.Crm.Services;

namespace RushMyBookings.Crm.Controllers;

[Authorize]
public class RoleManagementController(IRolePermissionService rolePermissions) : Controller
{
    private bool EnsureSysAdmin() =>
        AttendanceAccess.IsSystemAdministrator(User) && AttendanceAccess.HasAttendanceAccess(User);

    [HttpGet]
    public async Task<IActionResult> Index(int? roleId)
    {
        if (!EnsureSysAdmin())
            return Forbid();

        ViewData["Title"] = "Role Management";
        ViewData["ActiveNav"] = "attendance-roles";

        try
        {
            var roles = await rolePermissions.GetRolesAsync();
            if (roles.Count == 0)
            {
                TempData["AttendanceError"] = "No roles found. Check the Roles table.";
                return View(null);
            }

            var selectedId = roleId ?? roles[0].RoleId;
            var model = await rolePermissions.GetEditModelAsync(selectedId);
            if (model is null)
            {
                TempData["AttendanceError"] = "Role not found.";
                return RedirectToAction(nameof(Index));
            }

            if (model.Groups.Count == 0)
            {
                TempData["AttendanceError"] =
                    "Permissions table is empty. Run Scripts/RolePermissions_Schema.sql on the attendance database.";
            }

            return View(model);
        }
        catch (Exception)
        {
            TempData["AttendanceError"] =
                "Cannot load permissions. Run Scripts/RolePermissions_Schema.sql on the attendance database first.";
            return View(null);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(int roleId, string[]? permissions)
    {
        if (!EnsureSysAdmin())
            return Forbid();

        try
        {
            var result = await rolePermissions.SaveRolePermissionsAsync(
                roleId,
                permissions ?? []);

            TempData[result.Ok ? "AttendanceSuccess" : "AttendanceError"] = result.Message;
        }
        catch (Exception)
        {
            TempData["AttendanceError"] =
                "Cannot save. Run Scripts/RolePermissions_Schema.sql on the attendance database first.";
        }

        return RedirectToAction(nameof(Index), new { roleId });
    }
}
