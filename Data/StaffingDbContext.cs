using Microsoft.EntityFrameworkCore;
using RushMyBookings.Crm.Entities.Staffing;

namespace RushMyBookings.Crm.Data;

/// <summary>IT Staffing tables on the same SQL Server as attendance (separate from flight bookings).</summary>
public class StaffingDbContext(DbContextOptions<StaffingDbContext> options) : DbContext(options)
{
    public DbSet<StaffingAccount> Accounts => Set<StaffingAccount>();
    public DbSet<StaffingContact> Contacts => Set<StaffingContact>();
    public DbSet<StaffingOpportunity> Opportunities => Set<StaffingOpportunity>();
    public DbSet<StaffingStageHistory> StageHistories => Set<StaffingStageHistory>();
    public DbSet<StaffingActivity> Activities => Set<StaffingActivity>();
    public DbSet<StaffingMeeting> Meetings => Set<StaffingMeeting>();
    public DbSet<StaffingTask> Tasks => Set<StaffingTask>();
    public DbSet<VendorOnboarding> Onboardings => Set<VendorOnboarding>();
    public DbSet<StaffingDocument> Documents => Set<StaffingDocument>();
    public DbSet<StaffingAuditEvent> AuditEvents => Set<StaffingAuditEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StaffingAccount>(e =>
        {
            e.ToTable("StaffingAccounts");
            e.HasKey(x => x.AccountId);
            e.HasIndex(x => x.AccountCode).IsUnique();
            e.HasIndex(x => x.AssignedBdmEmployeeId);
            e.HasIndex(x => x.PipelineStage);
            e.Property(x => x.CompanyName).IsRequired();
            e.Property(x => x.AccountType).IsRequired();
            e.Property(x => x.PipelineStage).IsRequired();
        });

        modelBuilder.Entity<StaffingContact>(e =>
        {
            e.ToTable("StaffingContacts");
            e.HasKey(x => x.ContactId);
            e.HasIndex(x => x.Email);
            e.HasIndex(x => x.AccountId);
            e.Property(x => x.FullName).IsRequired();
            e.HasOne(x => x.Account)
                .WithMany(a => a.Contacts)
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StaffingOpportunity>(e =>
        {
            e.ToTable("StaffingOpportunities");
            e.HasKey(x => x.OpportunityId);
            e.HasIndex(x => x.AccountId);
            e.Property(x => x.Title).IsRequired();
            e.HasOne(x => x.Account)
                .WithMany(a => a.Opportunities)
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StaffingStageHistory>(e =>
        {
            e.ToTable("StaffingStageHistories");
            e.HasKey(x => x.StageHistoryId);
            e.HasIndex(x => x.AccountId);
            e.Property(x => x.ToStage).IsRequired();
            e.HasOne(x => x.Account)
                .WithMany(a => a.StageHistory)
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StaffingActivity>(e =>
        {
            e.ToTable("StaffingActivities");
            e.HasKey(x => x.ActivityId);
            e.HasIndex(x => new { x.AccountId, x.ActivityAt });
            e.HasIndex(x => x.OwnerEmployeeId);
            e.Property(x => x.Summary).IsRequired();
            e.HasOne(x => x.Account)
                .WithMany(a => a.Activities)
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StaffingMeeting>(e =>
        {
            e.ToTable("StaffingMeetings");
            e.HasKey(x => x.MeetingId);
            e.HasIndex(x => new { x.AccountId, x.Status });
            e.HasIndex(x => x.OwnerEmployeeId);
            e.Property(x => x.Purpose).IsRequired();
            e.HasOne(x => x.Account)
                .WithMany(a => a.Meetings)
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StaffingTask>(e =>
        {
            e.ToTable("StaffingTasks");
            e.HasKey(x => x.TaskId);
            e.HasIndex(x => new { x.OwnerEmployeeId, x.Status, x.DueDate });
            e.Property(x => x.Title).IsRequired();
            e.HasOne(x => x.Account)
                .WithMany(a => a.Tasks)
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VendorOnboarding>(e =>
        {
            e.ToTable("StaffingVendorOnboardings");
            e.HasKey(x => x.OnboardingId);
            e.HasIndex(x => x.AccountId);
            e.HasOne(x => x.Account)
                .WithMany(a => a.Onboardings)
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StaffingDocument>(e =>
        {
            e.ToTable("StaffingDocuments");
            e.HasKey(x => x.DocumentId);
            e.HasIndex(x => x.AccountId);
            e.Property(x => x.StoredFileName).IsRequired();
            e.HasOne(x => x.Account)
                .WithMany(a => a.Documents)
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StaffingAuditEvent>(e =>
        {
            e.ToTable("StaffingAuditEvents");
            e.HasKey(x => x.AuditEventId);
            e.HasIndex(x => new { x.AccountId, x.OccurredAt });
            e.Property(x => x.Action).IsRequired();
            e.Property(x => x.EntityType).IsRequired();
        });
    }
}
