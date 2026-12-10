using Microsoft.EntityFrameworkCore;
using RushMyBookings.Crm.Entities.Attendance;

namespace RushMyBookings.Crm.Data
{
    public static class LeaveModelConfiguration
    {
        public static ModelBuilder ApplyLeaveMapping(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LeaveType>(e =>
            {
                e.ToTable("LeaveTypes");
                e.HasKey(x => x.LeaveTypeId);
                e.Property(x => x.Name).HasMaxLength(100);
                e.Property(x => x.Code).HasMaxLength(10);
                e.Property(x => x.AnnualQuota).HasPrecision(5, 1);
            });

            modelBuilder.Entity<LeaveRequest>(e =>
            {
                e.ToTable("LeaveRequests");
                e.HasKey(x => x.LeaveRequestId);
                e.Property(x => x.TotalDays).HasPrecision(4, 1);
                e.Property(x => x.Reason).HasMaxLength(500);
                e.Property(x => x.ReviewerRemarks).HasMaxLength(300);
                e.Property(x => x.Status).HasMaxLength(20).HasConversion<string>();
            });

            modelBuilder.Entity<LeavePolicy>(e =>
            {
                e.ToTable("LeavePolicies");
                e.HasKey(x => x.LeavePolicyId);
                e.Property(x => x.Title).HasMaxLength(150);
            });

            modelBuilder.Entity<LeaveRequestDetail>(e =>
            {
                e.HasNoKey();
                e.ToView("vw_LeaveRequestDetails");
                e.Property(x => x.TotalDays).HasPrecision(4, 1);
                e.Property(x => x.Status).HasConversion<string>();
            });

            return modelBuilder;
        }
    }
}
