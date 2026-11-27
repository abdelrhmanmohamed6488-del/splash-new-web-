using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Splash.Data.Entities;

namespace Splash.Data.Configurations;

public class JobVacancyConfiguration : IEntityTypeConfiguration<JobVacancy>
{
    public void Configure(EntityTypeBuilder<JobVacancy> b)
    {
        b.ToTable("JobVacancies", t =>
            t.HasCheckConstraint("CK_JobVacancies_Experience", "[MinExperienceYears] IS NULL OR [MinExperienceYears] BETWEEN 0 AND 50"));
        b.ConfigurePublishable();
        b.Property(x => x.ReferenceCode).HasMaxLength(Len.Reference).IsUnicode(false).IsRequired();
        b.HasIndex(x => x.ReferenceCode).IsUnique().HasFilter("[IsDeleted] = 0");
        b.Bilingual(x => x.TitleEn, x => x.TitleAr, Len.Name, required: true);
        b.Bilingual(x => x.LocationEn, x => x.LocationAr, Len.Name);
        b.AsString(x => x.EmploymentType);
        b.Bilingual(x => x.DescriptionEn, x => x.DescriptionAr, null);
        b.Bilingual(x => x.RequirementsEn, x => x.RequirementsAr, null);
        b.HasIndex(x => x.DivisionId);
        b.HasIndex(x => new { x.IsPublished, x.ClosingOn });
        b.HasOne(x => x.Division).WithMany(d => d.Vacancies).HasForeignKey(x => x.DivisionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
    public void Configure(EntityTypeBuilder<JobApplication> b)
    {
        b.ToTable("JobApplications", t =>
            t.HasCheckConstraint("CK_JobApplications_Experience", "[YearsExperience] IS NULL OR [YearsExperience] BETWEEN 0 AND 60"));
        b.ConfigureAuditable();
        b.Property(x => x.ReferenceNo).HasMaxLength(Len.Reference).IsUnicode(false).IsRequired();
        b.HasIndex(x => x.ReferenceNo).IsUnique();
        b.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        b.Property(x => x.Email).HasMaxLength(Len.Email).IsRequired();
        b.Property(x => x.Phone).HasMaxLength(Len.Phone).IsRequired();
        b.Property(x => x.CurrentJobTitle).HasMaxLength(150);
        b.Property(x => x.LinkedInUrl).HasMaxLength(Len.Url);
        b.Property(x => x.CoverLetter).HasMaxLength(Len.LongText);
        b.AsString(x => x.Status).HasDefaultValue(ApplicationStatus.New);
        b.Property(x => x.SubmittedIp).HasMaxLength(45).IsUnicode(false);
        b.HasIndex(x => new { x.VacancyId, x.Status });
        b.HasIndex(x => x.Email);
        b.HasIndex(x => x.CvFileId);
        b.HasOne(x => x.Vacancy).WithMany(v => v.Applications).HasForeignKey(x => x.VacancyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CvFile).WithMany().HasForeignKey(x => x.CvFileId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class InquiryCategoryConfiguration : IEntityTypeConfiguration<InquiryCategory>
{
    public void Configure(EntityTypeBuilder<InquiryCategory> b)
    {
        b.ConfigureLookup("InquiryCategories");
        b.HasIndex(x => x.DefaultServiceCategoryId);
        b.HasOne(x => x.DefaultServiceCategory).WithMany().HasForeignKey(x => x.DefaultServiceCategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class InquiryConfiguration : IEntityTypeConfiguration<Inquiry>
{
    public void Configure(EntityTypeBuilder<Inquiry> b)
    {
        b.ToTable("Inquiries", t =>
            t.HasCheckConstraint("CK_Inquiries_Language", "[PreferredLanguage] IN ('en','ar')"));
        b.ConfigureAuditable();
        b.Property(x => x.ReferenceNo).HasMaxLength(Len.Reference).IsUnicode(false).IsRequired();
        b.HasIndex(x => x.ReferenceNo).IsUnique();
        b.Property(x => x.CompanyName).HasMaxLength(Len.Name).IsRequired();
        b.Property(x => x.ContactPerson).HasMaxLength(150).IsRequired();
        b.Property(x => x.Email).HasMaxLength(Len.Email).IsRequired();
        b.Property(x => x.Phone).HasMaxLength(Len.Phone).IsRequired();
        b.Property(x => x.Location).HasMaxLength(Len.Name);
        b.Property(x => x.CountryCode).HasMaxLength(2).IsFixedLength().IsUnicode(false);
        b.Property(x => x.ProjectDetails).HasMaxLength(Len.LongText);
        b.Property(x => x.EquipmentDetails).HasMaxLength(Len.LongText);
        b.Property(x => x.AdditionalRequirements).HasMaxLength(Len.LongText);
        b.Property(x => x.PreferredLanguage).HasMaxLength(2).IsFixedLength().IsUnicode(false).HasDefaultValue("en");
        b.Property(x => x.SourceUrl).HasMaxLength(Len.Url);
        b.AsString(x => x.Status).HasDefaultValue(InquiryStatus.New);
        b.Property(x => x.SubmittedIp).HasMaxLength(45).IsUnicode(false);
        b.Property(x => x.UserAgent).HasMaxLength(Len.Url);
        // Admin inbox: filter by status, newest first.
        b.HasIndex(x => new { x.Status, x.CreatedAt }).IsDescending(false, true);
        b.HasIndex(x => x.CategoryId);
        b.HasIndex(x => x.ServiceId);
        b.HasIndex(x => x.AssignedToUserId);
        b.HasIndex(x => x.Email);
        b.HasOne(x => x.Category).WithMany(c => c.Inquiries).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Service).WithMany().HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.AssignedToUser).WithMany(u => u.AssignedInquiries).HasForeignKey(x => x.AssignedToUserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class InquiryAttachmentConfiguration : IEntityTypeConfiguration<InquiryAttachment>
{
    public void Configure(EntityTypeBuilder<InquiryAttachment> b)
    {
        b.ToTable("InquiryAttachments");
        b.HasKey(x => x.Id);
        b.HasIndex(x => new { x.InquiryId, x.FileId }).IsUnique();
        b.HasIndex(x => x.FileId);
        b.HasOne(x => x.Inquiry).WithMany(i => i.Attachments).HasForeignKey(x => x.InquiryId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.File).WithMany().HasForeignKey(x => x.FileId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> b)
    {
        b.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        b.Property(x => x.PreferredLanguage).HasMaxLength(2).IsFixedLength().IsUnicode(false).HasDefaultValue("en");
        b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.ToTable("AuditLogs");
        b.HasKey(x => x.Id);
        b.Property(x => x.TableName).HasMaxLength(128).IsRequired();
        b.Property(x => x.RecordKey).HasMaxLength(100).IsRequired();
        b.AsString(x => x.Action);
        b.Property(x => x.UserName).HasMaxLength(Len.User);
        b.Property(x => x.IpAddress).HasMaxLength(45).IsUnicode(false);
        b.Property(x => x.OccurredAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.TableName, x.RecordKey });
        b.HasIndex(x => x.OccurredAt);
    }
}
