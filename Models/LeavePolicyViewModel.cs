using RushMyBookings.Crm.ViewModels.Attendance;
using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Models
{
    //public record LeaveBalanceRow(
    //int LeaveTypeId, string Name, decimal Quota, decimal Approved, decimal Pending)
    //{
    //    public bool Unlimited => Quota == 0;
    //    public decimal Remaining => Unlimited ? 0 : Math.Max(0, Quota - Approved - Pending);
    //    public int UsedPercent => Unlimited ? 0 : (int)Math.Min(100, (Approved + Pending) / Quota * 100);
    //}

    //public class MyLeavesViewModel
    //{
    //    public int Year { get; set; }
    //    public IReadOnlyList<LeaveBalanceRow> Balances { get; set; } = [];
    //    public IReadOnlyList<LeaveRequest> Requests { get; set; } = [];
    //}

    //public class ApplyLeaveViewModel
    //{
    //    [Required(ErrorMessage = "Select a leave type")]
    //    [Display(Name = "Leave type")]
    //    public int LeaveTypeId { get; set; }

    //    [Required, Display(Name = "From")]
    //    public DateOnly FromDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    //    [Required, Display(Name = "To")]
    //    public DateOnly ToDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    //    [Display(Name = "Half day")]
    //    public bool IsHalfDay { get; set; }

    //    [Required(ErrorMessage = "Please add a reason"), StringLength(500)]
    //    public string Reason { get; set; } = "";

    //    public IReadOnlyList<LeaveType> Types { get; set; } = [];
    //    public IReadOnlyList<LeaveBalanceRow> Balances { get; set; } = [];
    //}

    //public class LeaveApprovalsViewModel
    //{
    //    public string Status { get; set; } = "Pending";   // Pending | Approved | Rejected | All
    //    public int Year { get; set; }
    //    public string? Search { get; set; }
    //    public bool CanApprove { get; set; }
    //    public string ScopeLabel { get; set; } = "";
    //    public IReadOnlyList<LeaveRequest> Rows { get; set; } = [];
    //    public int PendingCount { get; set; }
    //}

    //public class LeaveReviewInput
    //{
    //    public int Id { get; set; }
    //    public bool Approve { get; set; }
    //    public string? Remarks { get; set; }
    //    public string Status { get; set; } = "Pending";
    //}

    //public class LeavePolicyViewModel
    //{
    //    [Required, StringLength(150)]
    //    public string Title { get; set; } = "Leave Policy";

    //    [Required(ErrorMessage = "Policy text cannot be empty")]
    //    public string Content { get; set; } = "";

    //    public DateTime? UpdatedOn { get; set; }
    //    public string? UpdatedBy { get; set; }
    //    public bool CanEdit { get; set; }
    //}

    //public record LeaveResult(bool Ok, string Message);

}
