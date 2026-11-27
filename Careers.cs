namespace Splash.Data.Entities;

public class JobVacancy : PublishableEntity
{
    public string ReferenceCode { get; set; } = default!;
    public string TitleEn { get; set; } = default!;
    public string TitleAr { get; set; } = default!;
    public int? DivisionId { get; set; }
    public Division? Division { get; set; }
    public string? LocationEn { get; set; }
    public string? LocationAr { get; set; }
    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
    public int? MinExperienceYears { get; set; }
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? RequirementsEn { get; set; }
    public string? RequirementsAr { get; set; }
    public DateOnly? ClosingOn { get; set; }

    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}

/// <summary>Job application with CV. VacancyId null = general recruitment inquiry.</summary>
public class JobApplication : AuditableEntity
{
    public string ReferenceNo { get; set; } = default!;
    public int? VacancyId { get; set; }
    public JobVacancy? Vacancy { get; set; }

    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string? CurrentJobTitle { get; set; }
    public int? YearsExperience { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? CoverLetter { get; set; }
    public Guid CvFileId { get; set; }
    public StoredFile CvFile { get; set; } = default!;

    public ApplicationStatus Status { get; set; } = ApplicationStatus.New;
    public string? InternalNotes { get; set; }
    public bool ConsentGiven { get; set; }
    public string? SubmittedIp { get; set; }
}
