namespace Splash.Data.Entities;

/// <summary>Rows that are hidden instead of physically deleted.</summary>
public interface ISoftDelete
{
    bool IsDeleted { get; set; }
    DateTime? DeletedAt { get; set; }
    string? DeletedBy { get; set; }
}

/// <summary>Rows that record who created and last changed them (UTC).</summary>
public interface IAuditable
{
    DateTime CreatedAt { get; set; }
    string? CreatedBy { get; set; }
    DateTime? UpdatedAt { get; set; }
    string? UpdatedBy { get; set; }
}

/// <summary>Base for every CMS / business table: int key, audit, soft delete, concurrency token.</summary>
public abstract class AuditableEntity : IAuditable, ISoftDelete
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    public byte[] RowVersion { get; set; } = default!;
}

/// <summary>Base for public pages: URL slug, publish state, ordering and bilingual SEO metadata.</summary>
public abstract class PublishableEntity : AuditableEntity
{
    /// <summary>Latin, lower-case, shared by /en/... and /ar/... URLs.</summary>
    public string Slug { get; set; } = default!;
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public int SortOrder { get; set; }

    public string? MetaTitleEn { get; set; }
    public string? MetaTitleAr { get; set; }
    public string? MetaDescriptionEn { get; set; }
    public string? MetaDescriptionAr { get; set; }
}

/// <summary>Small admin-editable lookup lists (bilingual name, code, active flag).</summary>
public abstract class LookupEntity
{
    public int Id { get; set; }
    public string Code { get; set; } = default!;
    public string NameEn { get; set; } = default!;
    public string NameAr { get; set; } = default!;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
