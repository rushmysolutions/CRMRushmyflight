using RushMyBookings.Crm.Entities.Attendance;

namespace RushMyBookings.Crm.Models
{
    public enum LeaveStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Cancelled = 3
    }

    public class LeaveType
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";

        public decimal AnnualQuota { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class LeaveRequest
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public int LeaveTypeId { get; set; }
        public LeaveType? LeaveType { get; set; }

        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public bool IsHalfDay { get; set; }
        public decimal TotalDays { get; set; }
        public string Reason { get; set; } = "";

        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public DateTime AppliedOn { get; set; } = DateTime.UtcNow;

        public int? ReviewedById { get; set; }
        public Employee? ReviewedBy { get; set; }
        public DateTime? ReviewedOn { get; set; }
        public string? ReviewerRemarks { get; set; }
    }

    public class LeavePolicy
    {
        public int Id { get; set; }
        public string Title { get; set; } = "Leave Policy";

        public string Content { get; set; } = "";
        public DateTime UpdatedOn { get; set; } = DateTime.UtcNow;
        public int? UpdatedById { get; set; }
    }

}
