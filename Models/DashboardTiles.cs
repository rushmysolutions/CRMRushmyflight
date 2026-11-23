namespace RushMyBookings.Crm.Models
{
    public sealed class DashboardTiles
    {
        public int Confirmed { get; init; }
        public int Refunded { get; init; }
        public int Chargeback { get; init; }
        public int Pending { get; init; }
        public int Total { get; init; }
        public decimal TotalGrossMco { get; init; }
        public decimal TotalNetMco { get; init; }
        public decimal PendingGrossMco { get; init; }
        public decimal PendingNetMco { get; init; }
    }

}
