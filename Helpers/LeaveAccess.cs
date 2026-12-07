using System.Security.Claims;

namespace RushMyBookings.Crm.Helpers
{
    public static class LeaveAccess
    {
        // ---- adjust these to your real role names ----
        private static readonly string[] HrRoles = ["HR", "Hr"];
        private static readonly string[] TeamLeaderRoles = ["TeamLeader", "Team Leader", "TL"];

        /// <summary>Set to true if Admin should also be able to approve.</summary>
        public const bool AdminCanApprove = false;

        private static string Role(ClaimsPrincipal u) =>
            AttendanceAccess.GetAttendanceRole(u)?.ToString()?.Trim() ?? "";

        private static bool In(ClaimsPrincipal u, string[] roles) =>
            roles.Any(r => string.Equals(r, Role(u), StringComparison.OrdinalIgnoreCase));

        public static bool IsHr(ClaimsPrincipal u) => In(u, HrRoles);
        public static bool IsTeamLeader(ClaimsPrincipal u) => In(u, TeamLeaderRoles);
        public static bool IsAdmin(ClaimsPrincipal u) => AttendanceAccess.IsSystemAdministrator(u);

        /// <summary>HR + Admin see every request.</summary>
        public static bool CanViewAll(ClaimsPrincipal u) => IsHr(u) || IsAdmin(u);

        /// <summary>Who may open the Approvals screen.</summary>
        public static bool CanOpenApprovals(ClaimsPrincipal u) => IsHr(u) || IsTeamLeader(u) || IsAdmin(u);

        /// <summary>Who may press Approve / Reject.</summary>
        public static bool CanApprove(ClaimsPrincipal u) =>
            IsHr(u) || IsTeamLeader(u) || (AdminCanApprove && IsAdmin(u));

        /// <summary>HR approves across all teams; Team Leader only own team.</summary>
        public static bool ApprovesAllTeams(ClaimsPrincipal u) =>
            IsHr(u) || (AdminCanApprove && IsAdmin(u));

        public static bool CanManagePolicy(ClaimsPrincipal u) => IsHr(u) || IsAdmin(u);
    }
}
