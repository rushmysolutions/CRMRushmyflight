namespace RushMyBookings.Crm.Entities.Attendance
{
    
    public enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected,
        Cancelled
    }

    /// <summary>Table: dbo.LeaveTypes</summary>
    public class LeaveType
    {
        public int LeaveTypeId { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";

        /// <summary>Yearly quota in days. 0 = no limit (e.g. Loss of Pay).</summary>
        public decimal AnnualQuota { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>Table: dbo.LeaveRequests (status is stored as text: Pending / Approved / ...)</summary>
    //public class LeaveRequest
    //{
    //    public int Id { get; set; }

    //    public int EmployeeId { get; set; }
    //    public Employee? Employee { get; set; }

    //    public int LeaveTypeId { get; set; }
    //    public LeaveType? LeaveType { get; set; }

    //    public DateOnly FromDate { get; set; }
    //    public DateOnly ToDate { get; set; }
    //    public bool IsHalfDay { get; set; }
    //    public decimal TotalDays { get; set; }
    //    public string Reason { get; set; } = "";

    //    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
    //    public DateTime AppliedOn { get; set; } = DateTime.UtcNow;

    //    public int? ReviewedById { get; set; }
    //    public Employee? ReviewedBy { get; set; }
    //    public DateTime? ReviewedOn { get; set; }
    //    public string? ReviewerRemarks { get; set; }
    //}
    public class LeaveRequest
    {
        public int LeaveRequestId { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public bool IsHalfDay { get; set; }
        public decimal TotalDays { get; set; }
        public string Reason { get; set; } = "";
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public int? ReviewedByEmployeeId { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? ReviewerRemarks { get; set; }
    }
    /// <summary>Table: dbo.LeavePolicies (single row). Plain text, rendered HTML-encoded.</summary>
    public class LeavePolicy
    {
        public int LeavePolicyId { get; set; }
        public string Title { get; set; } = "Leave Policy";
        public string Content { get; set; } = "";
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? UpdatedByEmployeeId { get; set; }
    }

    /// <summary>View: dbo.vw_LeaveRequestDetails (read-only, no key)</summary>
    public class LeaveRequestDetail
    {
        public int LeaveRequestId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = "";
        public string EmpCode { get; set; } = "";
        public int? TeamId { get; set; }
        public string? TeamName { get; set; }
        public int? EmployeeReportingLeadId { get; set; }
        public int? TeamLeadEmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public string LeaveTypeName { get; set; } = "";
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public bool IsHalfDay { get; set; }
        public decimal TotalDays { get; set; }
        public string Reason { get; set; } = "";
        public LeaveStatus Status { get; set; }
        public DateTime AppliedAt { get; set; }
        public int? ReviewedByEmployeeId { get; set; }
        public string? ReviewerName { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? ReviewerRemarks { get; set; }
    }
}
