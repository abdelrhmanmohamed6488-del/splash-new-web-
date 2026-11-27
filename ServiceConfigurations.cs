using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Splash.Data.Entities;

namespace Splash.Data.Configurations;

public class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategory>
{
    public void Configure(EntityTypeBuilder<ServiceCategory> b)
    {
        b.ToTable("ServiceCategories");
        b.ConfigurePublishable();
        b.Property(x => x.Code).HasMaxLength(Len.Code).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
        b.Bilingual(x => x.NameEn, x => x.NameAr, Len.Name, required: true);
        b.Bilingual(x => x.SummaryEn, x => x.SummaryAr, Len.Summary);
        b.Bilingual(x => x.BodyEn, x => x.BodyAr, null);
        b.Property(x => x.IconKey).HasMaxLength(Len.Icon);
        b.HasOne(x => x.CoverImage).WithMany().HasForeignKey(x => x.CoverImageId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> b)
    {
        b.ToTable("Services");
        b.ConfigurePublishable();
        b.Bilingual(x => x.NameEn, x => x.NameAr, Len.Name, required: true);
        b.Bilingual(x => x.SummaryEn, x => x.SummaryAr, Len.Summary);
        b.Bilingual(x => x.BodyEn, x => x.BodyAr, null);
        b.Property(x => x.IconKey).HasMaxLength(Len.Icon);
        b.HasIndex(x => new { x.CategoryId, x.SortOrder });
        b.HasOne(x => x.Category).WithMany(c => c.Services).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CoverImage).WithMany().HasForeignKey(x => x.CoverImageId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class IndustryConfiguration : IEntityTypeConfiguration<Industry>
{
    public void Configure(EntityTypeBuilder<Industry> b)
    {
        b.ToTable("Industries");
        b.ConfigurePublishable();
        b.Bilingual(x => x.NameEn, x => x.NameAr, Len.Name, required: true);
        b.Bilingual(x => x.SummaryEn, x => x.SummaryAr, Len.Summary);
        b.Bilingual(x => x.BodyEn, x => x.BodyAr, null);
        b.Property(x => x.IconKey).HasMaxLength(Len.Icon);
        b.HasOne(x => x.CoverImage).WithMany().HasForeignKey(x => x.CoverImageId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ServiceIndustryConfiguration : IEntityTypeConfiguration<ServiceIndustry>
{
    public void Configure(EntityTypeBuilder<ServiceIndustry> b)
    {
        b.ToTable("ServiceIndustries");
        b.HasKey(x => new { x.ServiceId, x.IndustryId });
        b.HasIndex(x => x.IndustryId);
        // Junction rows go with either side.
        b.HasOne(x => x.Service).WithMany(s => s.Industries).HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Industry).WithMany(i => i.Services).HasForeignKey(x => x.IndustryId).OnDelete(DeleteBehavior.Cascade);
    }
}
