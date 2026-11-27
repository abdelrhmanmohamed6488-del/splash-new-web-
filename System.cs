using Microsoft.AspNetCore.Identity;

namespace Splash.Data.Entities;

/// <summary>CMS / admin user (ASP.NET Core Identity, int keys).</summary>
public class AppUser : IdentityUser<int>
{
    public string FullName { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public string PreferredLanguage { get; set; } = "en";
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    public ICollection<Inquiry> AssignedInquiries { get; set; } = new List<Inquiry>();
}

/// <summary>Row-level change log written by AppDbContext.SaveChanges for every auditable table.</summary>
public class AuditLog
{
    public long Id { get; set; }
    public string TableName { get; set; } = default!;
    public string RecordKey { get; set; } = default!;
    public AuditAction Action { get; set; }
    /// <summary>JSON: { "Column": { "old": ..., "new": ... } }.</summary>
    public string? ChangesJson { get; set; }
    public string? UserName { get; set; }
    public string? IpAddress { get; set; }
    public DateTime OccurredAt { get; set; }
}
