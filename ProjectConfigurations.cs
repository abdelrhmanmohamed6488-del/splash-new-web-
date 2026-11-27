using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Splash.Data.Entities;

namespace Splash.Data.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> b)
    {
        b.ToTable("Projects", t =>
            t.HasCheckConstraint("CK_Projects_Dates", "[CompletedOn] IS NULL OR [StartedOn] IS NULL OR [CompletedOn] >= [StartedOn]"));
        b.ConfigurePublishable();
        b.Bilingual(x => x.TitleEn, x => x.TitleAr, Len.Name, required: true);
        b.Property(x => x.ClientName).HasMaxLength(Len.Name);
        b.Bilingual(x => x.LocationEn, x => x.LocationAr, Len.Name);
        b.Property(x => x.CountryCode).HasMaxLength(2).IsFixedLength().IsUnicode(false);
        b.Bilingual(x => x.ScopeOfWorkEn, x => x.ScopeOfWorkAr, null);
        b.Bilingual(x => x.EquipmentCoveredEn, x => x.EquipmentCoveredAr, Len.LongText);
        b.Bilingual(x => x.TechnicalActivitiesEn, x => x.TechnicalActivitiesAr, Len.LongText);
        b.Bilingual(x => x.CompletionNoteEn, x => x.CompletionNoteAr, Len.Name);
        b.HasIndex(x => x.IndustryId);
        b.HasIndex(x => new { x.IsPublished, x.IsFeatured, x.CompletedOn });
        b.HasOne(x => x.Industry).WithMany(i => i.Projects).HasForeignKey(x => x.IndustryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CoverImage).WithMany().HasForeignKey(x => x.CoverImageId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProjectServiceConfiguration : IEntityTypeConfiguration<ProjectService>
{
    public void Configure(EntityTypeBuilder<ProjectService> b)
    {
        b.ToTable("ProjectServices");
        b.HasKey(x => new { x.ProjectId, x.ServiceId });
        b.HasIndex(x => x.ServiceId);
        b.HasOne(x => x.Project).WithMany(p => p.Services).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Service).WithMany(s => s.Projects).HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class ProjectMediaConfiguration : IEntityTypeConfiguration<ProjectMedia>
{
    public void Configure(EntityTypeBuilder<ProjectMedia> b)
    {
        b.ToTable("ProjectMedia");
        b.HasKey(x => x.Id);
        b.AsString(x => x.Kind);
        b.Bilingual(x => x.CaptionEn, x => x.CaptionAr, 300);
        b.HasIndex(x => new { x.ProjectId, x.SortOrder });
        b.HasIndex(x => x.FileId);
        b.HasOne(x => x.Project).WithMany(p => p.Media).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.File).WithMany().HasForeignKey(x => x.FileId).OnDelete(DeleteBehavior.Restrict);
    }
}
