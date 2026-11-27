namespace Splash.Data.Entities;

/// <summary>Fixed site pages (home, about, quality, contact...). Key is the stable code the app looks up.</summary>
public class Page : PublishableEntity
{
    public string Key { get; set; } = default!;
    public string TitleEn { get; set; } = default!;
    public string TitleAr { get; set; } = default!;
    public string? SubtitleEn { get; set; }
    public string? SubtitleAr { get; set; }
    public string? BodyEn { get; set; }
    public string? BodyAr { get; set; }
    public Guid? HeroImageId { get; set; }
    public StoredFile? HeroImage { get; set; }

    public ICollection<ContentBlock> Blocks { get; set; } = new List<ContentBlock>();
}

/// <summary>
/// Repeating items inside a page: corporate values, "Why choose us" points,
/// working-approach steps, home-page stats. GroupKey says which list the item belongs to.
/// </summary>
public class ContentBlock : AuditableEntity
{
    public int PageId { get; set; }
    public Page Page { get; set; } = default!;
    public string GroupKey { get; set; } = default!;
    public string TitleEn { get; set; } = default!;
    public string TitleAr { get; set; } = default!;
    public string? BodyEn { get; set; }
    public string? BodyAr { get; set; }
    public string? IconKey { get; set; }
    public Guid? ImageId { get; set; }
    public StoredFile? Image { get; set; }
    public string? LinkUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; } = true;
}

/// <summary>Organisational divisions shown on About (section 9 of the spec).</summary>
public class Division : AuditableEntity
{
    public string NameEn { get; set; } = default!;
    public string NameAr { get; set; } = default!;
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? ResponsibilitiesEn { get; set; }
    public string? ResponsibilitiesAr { get; set; }
    public int? ServiceCategoryId { get; set; }
    public ServiceCategory? ServiceCategory { get; set; }
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; } = true;

    public ICollection<JobVacancy> Vacancies { get; set; } = new List<JobVacancy>();
}

public class NewsPost : PublishableEntity
{
    public NewsType Type { get; set; }
    public string TitleEn { get; set; } = default!;
    public string TitleAr { get; set; } = default!;
    public string? ExcerptEn { get; set; }
    public string? ExcerptAr { get; set; }
    public string? BodyEn { get; set; }
    public string? BodyAr { get; set; }
    public Guid? CoverImageId { get; set; }
    public StoredFile? CoverImage { get; set; }
    public bool IsFeatured { get; set; }
}

/// <summary>Downloadable company profile and approved technical documents, one file per language.</summary>
public class Document : AuditableEntity
{
    public DocumentCategory Category { get; set; }
    public string TitleEn { get; set; } = default!;
    public string TitleAr { get; set; } = default!;
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public Guid? FileEnId { get; set; }
    public StoredFile? FileEn { get; set; }
    public Guid? FileArId { get; set; }
    public StoredFile? FileAr { get; set; }
    public bool IsPublished { get; set; }
    public int SortOrder { get; set; }
    public int DownloadCount { get; set; }
}

/// <summary>
/// Certifications, accreditations, memberships and qualifications (Quality &amp; Accreditations page).
/// Valid / expired status is computed from ExpiresOn, not stored.
/// </summary>
public class Accreditation : AuditableEntity
{
    public AccreditationType Type { get; set; }
    public string NameEn { get; set; } = default!;
    public string NameAr { get; set; } = default!;
    public string? StandardCode { get; set; }
    public string? IssuingBody { get; set; }
    public string? CertificateNumber { get; set; }
    public string? ScopeEn { get; set; }
    public string? ScopeAr { get; set; }
    public DateOnly? IssuedOn { get; set; }
    public DateOnly? ExpiresOn { get; set; }
    public Guid? LogoId { get; set; }
    public StoredFile? Logo { get; set; }
    public Guid? CertificateFileId { get; set; }
    public StoredFile? CertificateFile { get; set; }
    public bool IsPublished { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>Office locations for Contact Us and Google Maps.</summary>
public class Office : AuditableEntity
{
    public string NameEn { get; set; } = default!;
    public string NameAr { get; set; } = default!;
    public string? AddressEn { get; set; }
    public string? AddressAr { get; set; }
    public string? City { get; set; }
    public string? CountryCode { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? WhatsAppNumber { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? MapEmbedUrl { get; set; }
    public bool IsHeadOffice { get; set; }
    public int SortOrder { get; set; }
}

public class SocialLink
{
    public int Id { get; set; }
    public string Platform { get; set; } = default!;
    public string Url { get; set; } = default!;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>Key/value settings (tagline, phone, WhatsApp, analytics id, upload limits).</summary>
public class SiteSetting
{
    public string Key { get; set; } = default!;
    public string Group { get; set; } = default!;
    public string? ValueEn { get; set; }
    public string? ValueAr { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
