using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Splash.Data.Entities;

namespace Splash.Data.Configurations;

public class StoredFileConfiguration : IEntityTypeConfiguration<StoredFile>
{
    public void Configure(EntityTypeBuilder<StoredFile> b)
    {
        b.ToTable("StoredFiles", t =>
        {
            t.HasCheckConstraint("CK_StoredFiles_SizeBytes", "[SizeBytes] > 0");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
        b.Property(x => x.OriginalFileName).HasMaxLength(255).IsRequired();
        b.Property(x => x.StorageKey).HasMaxLength(Len.Url).IsRequired();
        b.HasIndex(x => x.StorageKey).IsUnique();
        b.Property(x => x.ContentType).HasMaxLength(100).IsRequired();
        b.Property(x => x.Sha256).HasMaxLength(64).IsFixedLength().IsUnicode(false).IsRequired();
        b.HasIndex(x => x.Sha256);
        b.AsString(x => x.Purpose);
        b.AsString(x => x.ScanStatus).HasDefaultValue(ScanStatus.Pending);
        b.Bilingual(x => x.AltTextEn, x => x.AltTextAr, 250);
        b.Property(x => x.UploadedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.UploadedBy).HasMaxLength(Len.User);
        b.Property(x => x.DeletedBy).HasMaxLength(Len.User);
        b.HasIndex(x => x.Purpose);
        b.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class PageConfiguration : IEntityTypeConfiguration<Page>
{
    public void Configure(EntityTypeBuilder<Page> b)
    {
        b.ToTable("Pages");
        b.ConfigurePublishable();
        b.Property(x => x.Key).HasMaxLength(Len.Code).IsRequired();
        b.HasIndex(x => x.Key).IsUnique();
        b.Bilingual(x => x.TitleEn, x => x.TitleAr, Len.Name, required: true);
        b.Bilingual(x => x.SubtitleEn, x => x.SubtitleAr, Len.Summary);
        b.Bilingual(x => x.BodyEn, x => x.BodyAr, null);
        b.HasOne(x => x.HeroImage).WithMany().HasForeignKey(x => x.HeroImageId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ContentBlockConfiguration : IEntityTypeConfiguration<ContentBlock>
{
    public void Configure(EntityTypeBuilder<ContentBlock> b)
    {
        b.ToTable("ContentBlocks");
        b.ConfigureAuditable();
        b.Property(x => x.GroupKey).HasMaxLength(Len.Code).IsRequired();
        b.Bilingual(x => x.TitleEn, x => x.TitleAr, Len.Name, required: true);
        b.Bilingual(x => x.BodyEn, x => x.BodyAr, Len.LongText);
        b.Property(x => x.IconKey).HasMaxLength(Len.Icon);
        b.Property(x => x.LinkUrl).HasMaxLength(Len.Url);
        b.HasIndex(x => new { x.PageId, x.GroupKey, x.SortOrder });
        // Owned child of the page.
        b.HasOne(x => x.Page).WithMany(p => p.Blocks).HasForeignKey(x => x.PageId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Image).WithMany().HasForeignKey(x => x.ImageId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class DivisionConfiguration : IEntityTypeConfiguration<Division>
{
    public void Configure(EntityTypeBuilder<Division> b)
    {
        b.ToTable("Divisions");
        b.ConfigureAuditable();
        b.Bilingual(x => x.NameEn, x => x.NameAr, Len.Name, required: true);
        b.Bilingual(x => x.DescriptionEn, x => x.DescriptionAr, Len.LongText);
        b.Bilingual(x => x.ResponsibilitiesEn, x => x.ResponsibilitiesAr, Len.LongText);
        b.HasIndex(x => x.SortOrder);
        b.HasOne(x => x.ServiceCategory).WithMany().HasForeignKey(x => x.ServiceCategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class NewsPostConfiguration : IEntityTypeConfiguration<NewsPost>
{
    public void Configure(EntityTypeBuilder<NewsPost> b)
    {
        b.ToTable("NewsPosts");
        b.ConfigurePublishable();
        b.AsString(x => x.Type);
        b.Bilingual(x => x.TitleEn, x => x.TitleAr, Len.Name, required: true);
        b.Bilingual(x => x.ExcerptEn, x => x.ExcerptAr, Len.Summary);
        b.Bilingual(x => x.BodyEn, x => x.BodyAr, null);
        // News list: newest published first.
        b.HasIndex(x => new { x.IsPublished, x.PublishedAt }).IsDescending(false, true);
        b.HasOne(x => x.CoverImage).WithMany().HasForeignKey(x => x.CoverImageId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> b)
    {
        b.ToTable("Documents", t =>
            t.HasCheckConstraint("CK_Documents_HasFile", "[FileEnId] IS NOT NULL OR [FileArId] IS NOT NULL"));
        b.ConfigureAuditable();
        b.AsString(x => x.Category);
        b.Bilingual(x => x.TitleEn, x => x.TitleAr, Len.Name, required: true);
        b.Bilingual(x => x.DescriptionEn, x => x.DescriptionAr, Len.Summary);
        b.HasIndex(x => new { x.Category, x.IsPublished, x.SortOrder });
        b.HasOne(x => x.FileEn).WithMany().HasForeignKey(x => x.FileEnId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.FileAr).WithMany().HasForeignKey(x => x.FileArId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AccreditationConfiguration : IEntityTypeConfiguration<Accreditation>
{
    public void Configure(EntityTypeBuilder<Accreditation> b)
    {
        b.ToTable("Accreditations", t =>
            t.HasCheckConstraint("CK_Accreditations_Dates", "[ExpiresOn] IS NULL OR [IssuedOn] IS NULL OR [ExpiresOn] >= [IssuedOn]"));
        b.ConfigureAuditable();
        b.AsString(x => x.Type);
        b.Bilingual(x => x.NameEn, x => x.NameAr, Len.Name, required: true);
        b.Property(x => x.StandardCode).HasMaxLength(Len.Code);
        b.Property(x => x.IssuingBody).HasMaxLength(Len.Name);
        b.Property(x => x.CertificateNumber).HasMaxLength(100);
        b.Bilingual(x => x.ScopeEn, x => x.ScopeAr, Len.LongText);
        b.HasIndex(x => new { x.Type, x.IsPublished, x.SortOrder });
        b.HasIndex(x => x.ExpiresOn);
        b.HasOne(x => x.Logo).WithMany().HasForeignKey(x => x.LogoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CertificateFile).WithMany().HasForeignKey(x => x.CertificateFileId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class OfficeConfiguration : IEntityTypeConfiguration<Office>
{
    public void Configure(EntityTypeBuilder<Office> b)
    {
        b.ToTable("Offices");
        b.ConfigureAuditable();
        b.Bilingual(x => x.NameEn, x => x.NameAr, Len.Name, required: true);
        b.Bilingual(x => x.AddressEn, x => x.AddressAr, Len.Summary);
        b.Property(x => x.City).HasMaxLength(100);
        b.Property(x => x.CountryCode).HasMaxLength(2).IsFixedLength().IsUnicode(false);
        b.Property(x => x.Phone).HasMaxLength(Len.Phone);
        b.Property(x => x.WhatsAppNumber).HasMaxLength(Len.Phone);
        b.Property(x => x.Email).HasMaxLength(Len.Email);
        b.Property(x => x.Latitude).HasPrecision(9, 6);
        b.Property(x => x.Longitude).HasPrecision(9, 6);
        b.Property(x => x.MapEmbedUrl).HasMaxLength(2000);
        // Only one live head office.
        b.HasIndex(x => x.IsHeadOffice).IsUnique().HasFilter("[IsHeadOffice] = 1 AND [IsDeleted] = 0");
    }
}

public class SocialLinkConfiguration : IEntityTypeConfiguration<SocialLink>
{
    public void Configure(EntityTypeBuilder<SocialLink> b)
    {
        b.ToTable("SocialLinks");
        b.HasKey(x => x.Id);
        b.Property(x => x.Platform).HasMaxLength(Len.Code).IsRequired();
        b.HasIndex(x => x.Platform).IsUnique();
        b.Property(x => x.Url).HasMaxLength(Len.Url).IsRequired();
    }
}

public class SiteSettingConfiguration : IEntityTypeConfiguration<SiteSetting>
{
    public void Configure(EntityTypeBuilder<SiteSetting> b)
    {
        b.ToTable("SiteSettings");
        b.HasKey(x => x.Key);
        b.Property(x => x.Key).HasMaxLength(100);
        b.Property(x => x.Group).HasMaxLength(Len.Code).IsRequired();
        b.Bilingual(x => x.ValueEn, x => x.ValueAr, 2000);
        b.Property(x => x.UpdatedBy).HasMaxLength(Len.User);
        b.HasIndex(x => x.Group);
    }
}
