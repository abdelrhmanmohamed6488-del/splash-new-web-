namespace Splash.Data.Entities;

public class DeliveryMethod : LookupEntity
{
    public ICollection<TrainingCourseDeliveryMethod> Courses { get; set; } = new List<TrainingCourseDeliveryMethod>();
}

public class TrainingCourse : PublishableEntity
{
    public string Code { get; set; } = default!;
    public string TitleEn { get; set; } = default!;
    public string TitleAr { get; set; } = default!;
    public string? SummaryEn { get; set; }
    public string? SummaryAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? ObjectivesEn { get; set; }
    public string? ObjectivesAr { get; set; }
    public string? TargetAudienceEn { get; set; }
    public string? TargetAudienceAr { get; set; }
    public decimal? DurationHours { get; set; }
    public CourseLevel Level { get; set; } = CourseLevel.Basic;
    public bool HasCompletionCertificate { get; set; } = true;
    public bool IsRegistrationOpen { get; set; } = true;
    public bool IsFeatured { get; set; }
    public Guid? CoverImageId { get; set; }
    public StoredFile? CoverImage { get; set; }

    public ICollection<TrainingCourseDeliveryMethod> DeliveryMethods { get; set; } = new List<TrainingCourseDeliveryMethod>();
    public ICollection<TrainingSession> Sessions { get; set; } = new List<TrainingSession>();
}

/// <summary>M–N: how a course can be delivered (classroom, on-site, workshop...).</summary>
public class TrainingCourseDeliveryMethod
{
    public int CourseId { get; set; }
    public TrainingCourse Course { get; set; } = default!;
    public int DeliveryMethodId { get; set; }
    public DeliveryMethod DeliveryMethod { get; set; } = default!;
}

/// <summary>A scheduled public run of a course that people can register for.</summary>
public class TrainingSession : AuditableEntity
{
    public int CourseId { get; set; }
    public TrainingCourse Course { get; set; } = default!;
    public int DeliveryMethodId { get; set; }
    public DeliveryMethod DeliveryMethod { get; set; } = default!;
    public DateOnly StartsOn { get; set; }
    public DateOnly EndsOn { get; set; }
    /// <summary>en, ar or both.</summary>
    public string LanguageCode { get; set; } = "en";
    public string? LocationEn { get; set; }
    public string? LocationAr { get; set; }
    public int Capacity { get; set; }
    public decimal? Fee { get; set; }
    public string? CurrencyCode { get; set; }
    public SessionStatus Status { get; set; } = SessionStatus.Scheduled;

    public ICollection<TrainingRegistration> Registrations { get; set; } = new List<TrainingRegistration>();
}

/// <summary>
/// Online training registration or corporate training request. SessionId is null when the
/// visitor asks for a course with no scheduled date (in-house / customised training).
/// </summary>
public class TrainingRegistration : AuditableEntity
{
    public string ReferenceNo { get; set; } = default!;
    public int CourseId { get; set; }
    public TrainingCourse Course { get; set; } = default!;
    public int? SessionId { get; set; }
    public TrainingSession? Session { get; set; }
    public RegistrationType Type { get; set; }

    public string? CompanyName { get; set; }
    public string ContactPerson { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public int ParticipantsCount { get; set; } = 1;
    public int? PreferredDeliveryMethodId { get; set; }
    public DeliveryMethod? PreferredDeliveryMethod { get; set; }
    public DateOnly? PreferredDate { get; set; }
    public string? Location { get; set; }
    public string? Notes { get; set; }
    public string PreferredLanguage { get; set; } = "en";

    public RegistrationStatus Status { get; set; } = RegistrationStatus.New;
    public string? InternalNotes { get; set; }
    public bool ConsentGiven { get; set; }
    public string? SubmittedIp { get; set; }

    public ICollection<TrainingParticipant> Participants { get; set; } = new List<TrainingParticipant>();
}

/// <summary>Named participants of a registration (optional at submission, filled in later).</summary>
public class TrainingParticipant
{
    public int Id { get; set; }
    public int RegistrationId { get; set; }
    public TrainingRegistration Registration { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string? JobTitle { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool? Attended { get; set; }
}
