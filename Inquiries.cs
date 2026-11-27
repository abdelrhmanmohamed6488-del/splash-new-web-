namespace Splash.Data.Entities;

/// <summary>The ten business inquiry categories (Request an Inspection, Request Load Testing...).</summary>
public class InquiryCategory : LookupEntity
{
    /// <summary>Division the inquiry is routed to by default; null for general / technical consultation.</summary>
    public int? DefaultServiceCategoryId { get; set; }
    public ServiceCategory? DefaultServiceCategory { get; set; }

    public ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();
}

/// <summary>RFQ / contact inquiry from the website.</summary>
public class Inquiry : AuditableEntity
{
    /// <summary>Human reference shown to the client, e.g. RFQ-2026-000123.</summary>
    public string ReferenceNo { get; set; } = default!;
    public int CategoryId { get; set; }
    public InquiryCategory Category { get; set; } = default!;
    public int? ServiceId { get; set; }
    public Service? Service { get; set; }

    public string CompanyName { get; set; } = default!;
    public string ContactPerson { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string? Location { get; set; }
    public string? CountryCode { get; set; }
    public string? ProjectDetails { get; set; }
    public string? EquipmentDetails { get; set; }
    public string? AdditionalRequirements { get; set; }
    public string PreferredLanguage { get; set; } = "en";
    public string? SourceUrl { get; set; }

    public InquiryStatus Status { get; set; } = InquiryStatus.New;
    public int? AssignedToUserId { get; set; }
    public AppUser? AssignedToUser { get; set; }
    public string? InternalNotes { get; set; }

    public bool ConsentGiven { get; set; }
    public string? SubmittedIp { get; set; }
    public string? UserAgent { get; set; }

    public ICollection<InquiryAttachment> Attachments { get; set; } = new List<InquiryAttachment>();
}

/// <summary>Documents and images attached to an inquiry for the initial technical assessment.</summary>
public class InquiryAttachment
{
    public int Id { get; set; }
    public int InquiryId { get; set; }
    public Inquiry Inquiry { get; set; } = default!;
    public Guid FileId { get; set; }
    public StoredFile File { get; set; } = default!;
}
