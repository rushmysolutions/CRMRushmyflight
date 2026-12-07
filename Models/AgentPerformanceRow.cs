namespace RushMyBookings.Crm.Models
{
    public sealed class AgentPerformanceRow
    {
        public int AgentId { get; init; }
        public string Name { get; init; } = "";
        public int Bookings { get; init; }
        public int Chargebacks { get; init; }
        public decimal GrossMco { get; init; }
        public decimal NetMco { get; init; }
        public decimal TotalCharged { get; init; }
    }
}
