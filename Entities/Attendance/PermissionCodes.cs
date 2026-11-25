namespace RushMyBookings.Crm.Entities.Attendance;

/// <summary>Stable permission codes stored in Permissions / RolePermissions.</summary>
public static class PermissionCodes
{
    public const string MarkOwnAttendance = "MarkOwnAttendance";
    public const string ViewTeam = "ViewTeam";
    public const string ViewAll = "ViewAll";
    public const string CloseMonth = "CloseMonth";

    public const string SkipIpRestriction = "SkipIpRestriction";
    public const string ManageIpAddresses = "ManageIpAddresses";

    public const string ManageEmployees = "ManageEmployees";

    public const string ManageTeamRoster = "ManageTeamRoster";
    public const string ManageAllRosters = "ManageAllRosters";
    public const string SetFlexibleTiming = "SetFlexibleTiming";

    public const string AccessStaffing = "AccessStaffing";
    public const string ViewOwnerDashboard = "ViewOwnerDashboard";
    public const string ViewAllStaffingAccounts = "ViewAllStaffingAccounts";

    public const string ClaimType = "attendance_permissions";

    public static readonly (string Code, string DisplayName, string ModuleGroup, int SortOrder)[] Catalog =
    [
        (MarkOwnAttendance, "Mark own attendance", "Attendance", 10),
        (ViewTeam, "View team attendance", "Attendance", 20),
        (ViewAll, "View all attendance", "Attendance", 30),
        (CloseMonth, "Close / lock month", "Attendance", 40),

        (SkipIpRestriction, "Skip IP restriction", "Security", 10),
        (ManageIpAddresses, "Manage Allowed IPs", "Security", 20),

        (ManageEmployees, "Manage employees & org lists", "Employees", 10),

        (ManageTeamRoster, "Manage team roster", "Roster", 10),
        (ManageAllRosters, "Manage all rosters / shifts", "Roster", 20),
        (SetFlexibleTiming, "Set flexible timing", "Roster", 30),

        (AccessStaffing, "Access IT Staffing", "IT Staffing", 10),
        (ViewOwnerDashboard, "Owner dashboard", "IT Staffing", 20),
        (ViewAllStaffingAccounts, "View all staffing accounts", "IT Staffing", 30)
    ];
}
