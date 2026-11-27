namespace Splash.Data.Entities;

/// <summary>The four principal service divisions (Lifting, Engineering/NDT, HSE, Training).</summary>
public class ServiceCategory : PublishableEntity
{
    public string Code { get; set; } = default!;
    public string NameEn { get; set; } = default!;
    public string NameAr { get; set; } = default!;
    public string? SummaryEn { get; set; }
    public string? SummaryAr { get; set; }
    /// <summary>Rich text, including the "process" / "assessment &amp; reporting" sections.</summary>
    public string? BodyEn { get; set; }
    public string? BodyAr { get; set; }
    public string? IconKey { get; set; }
    public Guid? CoverImageId { get; set; }
    public StoredFile? CoverImage { get; set; }

    public ICollection<Service> Services { get; set; } = new List<Service>();
}

/// <summary>One item of a division's scope, each with its own page (e.g. "Tower Cranes Inspection").</summary>
public class Service : PublishableEntity
{
    public int CategoryId { get; set; }
    public ServiceCategory Category { get; set; } = default!;
    public string NameEn { get; set; } = default!;
    public string NameAr { get; set; } = default!;
    public string? SummaryEn { get; set; }
    public string? SummaryAr { get; set; }
    public string? BodyEn { get; set; }
    public string? BodyAr { get; set; }
    public string? IconKey { get; set; }
    public Guid? CoverImageId { get; set; }
    public StoredFile? CoverImage { get; set; }
    public bool IsFeatured { get; set; }

    public ICollection<ServiceIndustry> Industries { get; set; } = new List<ServiceIndustry>();
    public ICollection<ProjectService> Projects { get; set; } = new List<ProjectService>();
}

public class Industry : PublishableEntity
{
    public string NameEn { get; set; } = default!;
    public string NameAr { get; set; } = default!;
    public string? SummaryEn { get; set; }
    public string? SummaryAr { get; set; }
    public string? BodyEn { get; set; }
    public string? BodyAr { get; set; }
    public string? IconKey { get; set; }
    public Guid? CoverImageId { get; set; }
    public StoredFile? CoverImage { get; set; }

    public ICollection<ServiceIndustry> Services { get; set; } = new List<ServiceIndustry>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}

/// <summary>M–N: which services are highlighted on which industry page.</summary>
public class ServiceIndustry
{
    public int ServiceId { get; set; }
    public Service Service { get; set; } = default!;
    public int IndustryId { get; set; }
    public Industry Industry { get; set; } = default!;
    public int SortOrder { get; set; }
}
