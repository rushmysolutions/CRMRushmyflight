using System.Security.Claims;
using RushMyBookings.Crm.Entities.Attendance;

namespace RushMyBookings.Crm.Helpers;

/// <summary>Who can open the IT Staffing module (Internal portal).</summary>
public static class StaffingAccess
{
    public static bool CanAccessStaffing(ClaimsPrincipal user)
    {
        if (!AttendanceAccess.IsInternalPortal(user) || !AttendanceAccess.HasAttendanceAccess(user))
            return false;

        return AttendanceAccess.HasPermission(user, PermissionCodes.AccessStaffing);
    }

    public static bool CanViewOwnerDashboard(ClaimsPrincipal user) =>
        AttendanceAccess.HasPermission(user, PermissionCodes.ViewOwnerDashboard);

    public static bool CanViewAllAccounts(ClaimsPrincipal user) =>
        AttendanceAccess.HasPermission(user, PermissionCodes.ViewAllStaffingAccounts);

    public static bool IsBdm(ClaimsPrincipal user)
    {
        var role = AttendanceAccess.GetAttendanceRole(user);
        return string.Equals(role, AttendanceRoles.StaffingBdm, StringComparison.OrdinalIgnoreCase);
    }
}
