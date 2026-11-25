using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Staffing;

public class StaffingTask
{
    public int TaskId { get; set; }

    public int AccountId { get; set; }

    public int OwnerEmployeeId { get; set; }

    [MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Details { get; set; }

    public DateOnly DueDate { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = StaffingTaskStatuses.Open;

    [MaxLength(20)]
    public string Priority { get; set; } = StaffingTaskPriorities.Normal;

    public bool ReminderEnabled { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedByEmployeeId { get; set; }
    public DateTime? CompletedAt { get; set; }

    public StaffingAccount? Account { get; set; }
}
