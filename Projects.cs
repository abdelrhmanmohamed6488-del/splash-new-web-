namespace Splash.Data.Entities;

/// <summary>Project profile with the nine fields from section 6 of the spec.</summary>
public class Project : PublishableEntity
{
    public string TitleEn { get; set; } = default!;
    public string TitleAr { get; set; } = default!;

    /// <summary>Stored for admins; shown publicly only when IsClientNamePublic (publication authorised).</summary>
    public string? ClientName { get; set; }
    public bool IsClientNamePublic { get; set; }
    public int? IndustryId { get; set; }
    public Industry? Industry { get; set; }

    public string? LocationEn { get; set; }
    public string? LocationAr { get; set; }
    public string? CountryCode { get; set; }

    public string? ScopeOfWorkEn { get; set; }
    public string? ScopeOfWorkAr { get; set; }
    public string? EquipmentCoveredEn { get; set; }
    public string? EquipmentCoveredAr { get; set; }
    public string? TechnicalActivitiesEn { get; set; }
    public string? TechnicalActivitiesAr { get; set; }

    public DateOnly? StartedOn { get; set; }
    public DateOnly? CompletedOn { get; set; }
    /// <summary>Free text such as "Annual framework contract, ongoing".</summary>
    public string? CompletionNoteEn { get; set; }
    public string? CompletionNoteAr { get; set; }

    public Guid? CoverImageId { get; set; }
    public StoredFile? CoverImage { get; set; }
    public bool IsFeatured { get; set; }

    public ICollection<ProjectService> Services { get; set; } = new List<ProjectService>();
    public ICollection<ProjectMedia> Media { get; set; } = new List<ProjectMedia>();
}

/// <summary>M–N: services provided on a project.</summary>
public class ProjectService
{
    public int ProjectId { get; set; }
    public Project Project { get; set; } = default!;
    public int ServiceId { get; set; }
    public Service Service { get; set; } = default!;
}

/// <summary>Gallery images and publishable supporting documents of a project.</summary>
public class ProjectMedia
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = default!;
    public Guid FileId { get; set; }
    public StoredFile File { get; set; } = default!;
    public ProjectMediaKind Kind { get; set; }
    public string? CaptionEn { get; set; }
    public string? CaptionAr { get; set; }
    public bool IsPublic { get; set; } = true;
    public int SortOrder { get; set; }
}
