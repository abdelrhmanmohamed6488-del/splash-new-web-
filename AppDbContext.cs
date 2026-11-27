using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Splash.Data.Entities;
using Splash.Data.Seed;

namespace Splash.Data;

/// <summary>Who is making the change (implemented in the web app from HttpContext).</summary>
public interface ICurrentUser
{
    string? UserName { get; }
    string? IpAddress { get; }
}

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<int>, int>
{
    private readonly ICurrentUser? _currentUser;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUser? currentUser = null)
        : base(options)
    {
        _currentUser = currentUser;
        // Remove() on a soft-deletable parent must not hard-delete its tracked children
        // (gallery, junction rows) before SaveChanges turns the delete into IsDeleted = 1.
        // Real deletes still cascade in the database through the FK rules.
        ChangeTracker.CascadeDeleteTiming = CascadeTiming.Never;
    }

    // Note: bool columns whose default is true (IsActive, IsPublished on blocks...) get that
    // default from the C# initialiser, not HasDefaultValue(true), so an explicit false is saved.

    // Files
    public DbSet<StoredFile> StoredFiles => Set<StoredFile>();

    // CMS content
    public DbSet<Page> Pages => Set<Page>();
    public DbSet<ContentBlock> ContentBlocks => Set<ContentBlock>();
    public DbSet<Division> Divisions => Set<Division>();
    public DbSet<NewsPost> NewsPosts => Set<NewsPost>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Accreditation> Accreditations => Set<Accreditation>();
    public DbSet<Office> Offices => Set<Office>();
    public DbSet<SocialLink> SocialLinks => Set<SocialLink>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

    // Services, industries, projects
    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Industry> Industries => Set<Industry>();
    public DbSet<ServiceIndustry> ServiceIndustries => Set<ServiceIndustry>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectService> ProjectServices => Set<ProjectService>();
    public DbSet<ProjectMedia> ProjectMedia => Set<ProjectMedia>();

    // Training
    public DbSet<DeliveryMethod> DeliveryMethods => Set<DeliveryMethod>();
    public DbSet<TrainingCourse> TrainingCourses => Set<TrainingCourse>();
    public DbSet<TrainingCourseDeliveryMethod> TrainingCourseDeliveryMethods => Set<TrainingCourseDeliveryMethod>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<TrainingRegistration> TrainingRegistrations => Set<TrainingRegistration>();
    public DbSet<TrainingParticipant> TrainingParticipants => Set<TrainingParticipant>();

    // Careers
    public DbSet<JobVacancy> JobVacancies => Set<JobVacancy>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();

    // Inquiries / RFQ
    public DbSet<InquiryCategory> InquiryCategories => Set<InquiryCategory>();
    public DbSet<Inquiry> Inquiries => Set<Inquiry>();
    public DbSet<InquiryAttachment> InquiryAttachments => Set<InquiryAttachment>();

    // System
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // Identity tables
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        SeedData.Apply(builder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        var audits = PrepareChanges();
        var result = base.SaveChanges(acceptAllChangesOnSuccess);
        if (WriteAudits(audits)) base.SaveChanges(acceptAllChangesOnSuccess);
        return result;
    }

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct = default)
    {
        var audits = PrepareChanges();
        var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
        if (WriteAudits(audits)) await base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
        return result;
    }

    /// <summary>Stamps audit columns, turns deletes into soft deletes, and captures the change set.</summary>
    private List<(EntityEntry Entry, AuditAction Action, Dictionary<string, object?> Changes)> PrepareChanges()
    {
        var now = DateTime.UtcNow;
        var user = _currentUser?.UserName;
        var audits = new List<(EntityEntry, AuditAction, Dictionary<string, object?>)>();

        foreach (var entry in ChangeTracker.Entries().ToList())
        {
            if (entry.Entity is AuditLog) continue;

            if (entry.State == EntityState.Deleted && entry.Entity is ISoftDelete soft)
            {
                entry.State = EntityState.Modified;
                soft.IsDeleted = true;
                soft.DeletedAt = now;
                soft.DeletedBy = user;
            }

            if (entry.Entity is IAuditable a)
            {
                if (entry.State == EntityState.Added) { a.CreatedAt = now; a.CreatedBy = user; }
                else if (entry.State == EntityState.Modified) { a.UpdatedAt = now; a.UpdatedBy = user; }
            }

            if (entry.Entity is not IAuditable || entry.State is EntityState.Unchanged or EntityState.Detached)
                continue;

            var action = entry.State switch
            {
                EntityState.Added => AuditAction.Insert,
                _ when entry.Entity is ISoftDelete { IsDeleted: true } && entry.Property(nameof(ISoftDelete.IsDeleted)).IsModified => AuditAction.Delete,
                _ => AuditAction.Update
            };

            var changes = new Dictionary<string, object?>();
            foreach (var p in entry.Properties)
            {
                if (p.Metadata.Name is nameof(AuditableEntity.RowVersion)) continue;
                if (entry.State == EntityState.Added)
                    changes[p.Metadata.Name] = new { @new = p.CurrentValue };
                else if (p.IsModified)
                    changes[p.Metadata.Name] = new { old = p.OriginalValue, @new = p.CurrentValue };
            }
            audits.Add((entry, action, changes));
        }
        return audits;
    }

    /// <summary>Writes audit rows after the save so generated keys are known.</summary>
    private bool WriteAudits(List<(EntityEntry Entry, AuditAction Action, Dictionary<string, object?> Changes)> audits)
    {
        if (audits.Count == 0) return false;
        foreach (var (entry, action, changes) in audits)
        {
            var key = string.Join(",", entry.Metadata.FindPrimaryKey()!.Properties
                .Select(p => entry.Property(p.Name).CurrentValue?.ToString()));
            AuditLogs.Add(new AuditLog
            {
                TableName = entry.Metadata.GetTableName() ?? entry.Metadata.ClrType.Name,
                RecordKey = key,
                Action = action,
                ChangesJson = JsonSerializer.Serialize(changes),
                UserName = _currentUser?.UserName,
                IpAddress = _currentUser?.IpAddress,
                OccurredAt = DateTime.UtcNow
            });
        }
        return true;
    }
}
