using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Staffing;

public class StaffingAuditEvent
{
    public int AuditEventId { get; set; }

    public int ActorEmployeeId { get; set; }

    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    [MaxLength(40)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(40)]
    public string EntityType { get; set; } = string.Empty;

    public int? EntityId { get; set; }

    public int? AccountId { get; set; }

    [MaxLength(2000)]
    public string? PreviousValues { get; set; }

    [MaxLength(2000)]
    public string? NewValues { get; set; }
}
