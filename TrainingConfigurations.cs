using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Splash.Data.Entities;

namespace Splash.Data.Configurations;

public class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
{
    public void Configure(EntityTypeBuilder<DeliveryMethod> b) => b.ConfigureLookup("DeliveryMethods");
}

public class TrainingCourseConfiguration : IEntityTypeConfiguration<TrainingCourse>
{
    public void Configure(EntityTypeBuilder<TrainingCourse> b)
    {
        b.ToTable("TrainingCourses", t =>
            t.HasCheckConstraint("CK_TrainingCourses_Duration", "[DurationHours] IS NULL OR [DurationHours] > 0"));
        b.ConfigurePublishable();
        b.Property(x => x.Code).HasMaxLength(Len.Reference).IsRequired();
        b.HasIndex(x => x.Code).IsUnique().HasFilter("[IsDeleted] = 0");
        b.Bilingual(x => x.TitleEn, x => x.TitleAr, Len.Name, required: true);
        b.Bilingual(x => x.SummaryEn, x => x.SummaryAr, Len.Summary);
        b.Bilingual(x => x.DescriptionEn, x => x.DescriptionAr, null);
        b.Bilingual(x => x.ObjectivesEn, x => x.ObjectivesAr, Len.LongText);
        b.Bilingual(x => x.TargetAudienceEn, x => x.TargetAudienceAr, Len.Summary);
        b.Property(x => x.DurationHours).HasPrecision(5, 1);
        b.AsString(x => x.Level);
        b.HasOne(x => x.CoverImage).WithMany().HasForeignKey(x => x.CoverImageId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class TrainingCourseDeliveryMethodConfiguration : IEntityTypeConfiguration<TrainingCourseDeliveryMethod>
{
    public void Configure(EntityTypeBuilder<TrainingCourseDeliveryMethod> b)
    {
        b.ToTable("TrainingCourseDeliveryMethods");
        b.HasKey(x => new { x.CourseId, x.DeliveryMethodId });
        b.HasIndex(x => x.DeliveryMethodId);
        b.HasOne(x => x.Course).WithMany(c => c.DeliveryMethods).HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.DeliveryMethod).WithMany(d => d.Courses).HasForeignKey(x => x.DeliveryMethodId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class TrainingSessionConfiguration : IEntityTypeConfiguration<TrainingSession>
{
    public void Configure(EntityTypeBuilder<TrainingSession> b)
    {
        b.ToTable("TrainingSessions", t =>
        {
            t.HasCheckConstraint("CK_TrainingSessions_Dates", "[EndsOn] >= [StartsOn]");
            t.HasCheckConstraint("CK_TrainingSessions_Capacity", "[Capacity] > 0");
            t.HasCheckConstraint("CK_TrainingSessions_Fee", "[Fee] IS NULL OR [Fee] >= 0");
            t.HasCheckConstraint("CK_TrainingSessions_Language", "[LanguageCode] IN ('en','ar','both')");
        });
        b.ConfigureAuditable();
        b.Property(x => x.LanguageCode).HasMaxLength(4).IsUnicode(false).HasDefaultValue("en");
        b.Bilingual(x => x.LocationEn, x => x.LocationAr, Len.Name);
        b.Property(x => x.Fee).HasPrecision(18, 2);
        b.Property(x => x.CurrencyCode).HasMaxLength(3).IsFixedLength().IsUnicode(false);
        b.AsString(x => x.Status).HasDefaultValue(SessionStatus.Scheduled);
        b.HasIndex(x => new { x.CourseId, x.StartsOn });
        b.HasIndex(x => new { x.Status, x.StartsOn });
        b.HasIndex(x => x.DeliveryMethodId);
        b.HasOne(x => x.Course).WithMany(c => c.Sessions).HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.DeliveryMethod).WithMany().HasForeignKey(x => x.DeliveryMethodId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class TrainingRegistrationConfiguration : IEntityTypeConfiguration<TrainingRegistration>
{
    public void Configure(EntityTypeBuilder<TrainingRegistration> b)
    {
        b.ToTable("TrainingRegistrations", t =>
        {
            t.HasCheckConstraint("CK_TrainingRegistrations_Participants", "[ParticipantsCount] BETWEEN 1 AND 500");
            t.HasCheckConstraint("CK_TrainingRegistrations_Language", "[PreferredLanguage] IN ('en','ar')");
        });
        b.ConfigureAuditable();
        b.Property(x => x.ReferenceNo).HasMaxLength(Len.Reference).IsUnicode(false).IsRequired();
        b.HasIndex(x => x.ReferenceNo).IsUnique();
        b.AsString(x => x.Type);
        b.Property(x => x.CompanyName).HasMaxLength(Len.Name);
        b.Property(x => x.ContactPerson).HasMaxLength(150).IsRequired();
        b.Property(x => x.Email).HasMaxLength(Len.Email).IsRequired();
        b.Property(x => x.Phone).HasMaxLength(Len.Phone).IsRequired();
        b.Property(x => x.Location).HasMaxLength(Len.Name);
        b.Property(x => x.Notes).HasMaxLength(Len.LongText);
        b.Property(x => x.PreferredLanguage).HasMaxLength(2).IsFixedLength().IsUnicode(false).HasDefaultValue("en");
        b.AsString(x => x.Status).HasDefaultValue(RegistrationStatus.New);
        b.Property(x => x.SubmittedIp).HasMaxLength(45).IsUnicode(false);
        b.HasIndex(x => new { x.Status, x.CreatedAt });
        b.HasIndex(x => x.CourseId);
        b.HasIndex(x => x.SessionId);
        b.HasIndex(x => x.PreferredDeliveryMethodId);
        b.HasIndex(x => x.Email);
        b.HasOne(x => x.Course).WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Session).WithMany(s => s.Registrations).HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.PreferredDeliveryMethod).WithMany().HasForeignKey(x => x.PreferredDeliveryMethodId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class TrainingParticipantConfiguration : IEntityTypeConfiguration<TrainingParticipant>
{
    public void Configure(EntityTypeBuilder<TrainingParticipant> b)
    {
        b.ToTable("TrainingParticipants");
        b.HasKey(x => x.Id);
        b.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        b.Property(x => x.JobTitle).HasMaxLength(150);
        b.Property(x => x.Email).HasMaxLength(Len.Email);
        b.Property(x => x.Phone).HasMaxLength(Len.Phone);
        b.HasIndex(x => x.RegistrationId);
        b.HasOne(x => x.Registration).WithMany(r => r.Participants).HasForeignKey(x => x.RegistrationId).OnDelete(DeleteBehavior.Cascade);
    }
}
