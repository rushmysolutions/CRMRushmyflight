using System.Security.Claims;
using RushMyBookings.Crm.Entities.Attendance;

namespace RushMyBookings.Crm.Helpers;

public static class AttendanceAccess
{
    public static int? GetEmployeeId(ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(AttendanceClaimTypes.EmployeeId);
        return int.TryParse(value, out var id) ? id : null;
    }

    public static string? GetAttendanceRole(ClaimsPrincipal user)
    {
        return user.FindFirstValue(AttendanceClaimTypes.AttendanceRole)
            ?? user.FindFirstValue(ClaimTypes.Role);
    }

    public static int? GetTeamId(ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(AttendanceClaimTypes.TeamId);
        return int.TryParse(value, out var id) ? id : null;
    }

    public static bool HasAttendanceAccess(ClaimsPrincipal user) =>
        GetEmployeeId(user).HasValue;

    public static bool IsSystemAdministrator(ClaimsPrincipal user)
    {
        var role = GetAttendanceRole(user);
        return string.Equals(role, AttendanceRoles.SystemAdministrator, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Checks the attendance_permissions claim (CSV set at login).
    /// SysAdmin always true. If claim is missing, uses the old hardcoded role rules.
    /// </summary>
    public static bool HasPermission(ClaimsPrincipal user, string permissionCode)
    {
        if (IsSystemAdministrator(user))
            return true;

        var csv = user.FindFirstValue(PermissionCodes.ClaimType);
        if (!string.IsNullOrWhiteSpace(csv))
        {
            foreach (var part in csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (string.Equals(part, permissionCode, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        // No claim yet (old session or tables not created) — keep previous hardcoded rules
        return LegacyRoleHasPermission(GetAttendanceRole(user), permissionCode);
    }

    private static bool LegacyRoleHasPermission(string? role, string permissionCode) =>
        permissionCode switch
        {
            PermissionCodes.ManageEmployees =>
                role is AttendanceRoles.Admin or AttendanceRoles.HR,

            PermissionCodes.ManageIpAddresses =>
                role is AttendanceRoles.Admin,

            PermissionCodes.SetFlexibleTiming =>
                role is AttendanceRoles.Admin,

            PermissionCodes.CloseMonth =>
                false,

            PermissionCodes.ViewAll =>
                role is AttendanceRoles.Admin or AttendanceRoles.HR or AttendanceRoles.Head,

            PermissionCodes.ViewTeam =>
                role is AttendanceRoles.TeamLead or AttendanceRoles.Admin
                    or AttendanceRoles.HR or AttendanceRoles.Head,

            PermissionCodes.ManageAllRosters =>
                role is AttendanceRoles.Admin or AttendanceRoles.HR,

            PermissionCodes.ManageTeamRoster =>
                role is AttendanceRoles.TeamLead or AttendanceRoles.Admin
                    or AttendanceRoles.Head or AttendanceRoles.HR,

            PermissionCodes.SkipIpRestriction =>
                false,

            PermissionCodes.MarkOwnAttendance =>
                role is AttendanceRoles.Employee or AttendanceRoles.TeamLead
                    or AttendanceRoles.HR or AttendanceRoles.Head or AttendanceRoles.Admin
                    or AttendanceRoles.StaffingBdm or AttendanceRoles.StaffingBdManager,

            PermissionCodes.AccessStaffing =>
                role is AttendanceRoles.StaffingBdm or AttendanceRoles.StaffingBdManager,

            PermissionCodes.ViewOwnerDashboard =>
                false,

            PermissionCodes.ViewAllStaffingAccounts =>
                role is AttendanceRoles.StaffingBdManager,

            _ => false
        };

    public static bool CanManageEmployees(ClaimsPrincipal user) =>
        HasPermission(user, PermissionCodes.ManageEmployees);

    public static bool CanManageIpAddresses(ClaimsPrincipal user) =>
        HasPermission(user, PermissionCodes.ManageIpAddresses);

    public static bool CanSetFlexibleTiming(ClaimsPrincipal user) =>
        HasPermission(user, PermissionCodes.SetFlexibleTiming);

    public static bool CanCloseMonth(ClaimsPrincipal user) =>
        HasPermission(user, PermissionCodes.CloseMonth);

    public static bool CanViewAll(ClaimsPrincipal user) =>
        HasPermission(user, PermissionCodes.ViewAll);

    public static bool CanViewTeam(ClaimsPrincipal user) =>
        HasPermission(user, PermissionCodes.ViewTeam);

    public static bool CanManageAllRosters(ClaimsPrincipal user) =>
        HasPermission(user, PermissionCodes.ManageAllRosters);

    public static bool CanManageTeamRoster(ClaimsPrincipal user) =>
        HasPermission(user, PermissionCodes.ManageTeamRoster);

    public static bool CanSkipIpRestriction(ClaimsPrincipal user) =>
        HasPermission(user, PermissionCodes.SkipIpRestriction);

    public static string GetLoginPortal(ClaimsPrincipal user) =>
        user.FindFirstValue(AttendanceClaimTypes.LoginPortal) ?? LoginPortals.Crm;

    public static bool IsCrmPortal(ClaimsPrincipal user) =>
        GetLoginPortal(user).Equals(LoginPortals.Crm, StringComparison.OrdinalIgnoreCase);

    public static bool IsInternalPortal(ClaimsPrincipal user) =>
        GetLoginPortal(user).Equals(LoginPortals.Internal, StringComparison.OrdinalIgnoreCase);

    public static string RoleDisplayName(string? role) => role switch
    {
        AttendanceRoles.SystemAdministrator => "System Administrator",
        AttendanceRoles.Admin => "Administrator",
        AttendanceRoles.TeamLead => "Team Lead",
        AttendanceRoles.HR => "HR",
        AttendanceRoles.Head => "Head",
        AttendanceRoles.Employee => "Employee",
        AttendanceRoles.StaffingBdm => "Staffing BDM",
        AttendanceRoles.StaffingBdManager => "Staffing BD Manager",
        _ => role ?? "—"
    };
}
