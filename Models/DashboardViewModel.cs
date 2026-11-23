namespace RushMyBookings.Crm.Models
{

    public sealed class DashboardViewModel
    {
        public DateTime FromLocal { get; init; }
        public DateTime ToLocal { get; init; }
        public decimal TargetAmount { get; init; } = 5001m;
        public DashboardTiles Tiles { get; init; } = new();
        public IReadOnlyList<string> StatusLabels { get; init; } = [];
        public IReadOnlyList<int> StatusCounts { get; init; } = [];
        public IReadOnlyList<AgentPerformanceRow> Agents { get; init; } = [];
        public IReadOnlyList<BookingSummary> RecentBookings { get; init; } = [];
        public NotificationViewmodel Dashboardnotification { get; set; }

        public string? AllnotificationMessage { get; set; }
    }
}
