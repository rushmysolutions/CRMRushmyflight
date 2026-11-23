namespace RushMyBookings.Crm.Entities
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public string? Message { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
