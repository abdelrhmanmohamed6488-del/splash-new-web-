using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Splash.Data.Entities;

namespace Splash.Data.Configurations;

/// <summary>Shared lengths so every table uses the same sizes.</summary>
internal static class Len
{
    public const int Code = 50;
    public const int Slug = 200;
    public const int Name = 200;
    public const int Summary = 1000;
    public const int LongText = 4000;
    public const int MetaTitle = 100;
    public const int MetaDescription = 300;
    public const int Icon = 50;
    public const int Url = 500;
    public const int Email = 256;
    public const int Phone = 30;
    public const int User = 256;
    public const int Reference = 20;
    public const int Enum = 30;
}

internal static class ConfigurationExtensions
{
    public static void ConfigureAuditable<T>(this EntityTypeBuilder<T> b) where T : AuditableEntity
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.CreatedBy).HasMaxLength(Len.User);
        b.Property(x => x.UpdatedBy).HasMaxLength(Len.User);
        b.Property(x => x.DeletedBy).HasMaxLength(Len.User);
        b.Property(x => x.IsDeleted).HasDefaultValue(false);
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasQueryFilter(x => !x.IsDeleted);
    }

    public static void ConfigurePublishable<T>(this EntityTypeBuilder<T> b) where T : PublishableEntity
    {
        b.ConfigureAuditable();
        b.Property(x => x.Slug).HasMaxLength(Len.Slug).IsRequired();
        // Unique among live rows only, so a soft-deleted page does not block reusing its slug.
        b.HasIndex(x => x.Slug).IsUnique().HasFilter("[IsDeleted] = 0");
        b.HasIndex(x => new { x.IsPublished, x.SortOrder });
        b.Property(x => x.MetaTitleEn).HasMaxLength(Len.MetaTitle);
        b.Property(x => x.MetaTitleAr).HasMaxLength(Len.MetaTitle);
        b.Property(x => x.MetaDescriptionEn).HasMaxLength(Len.MetaDescription);
        b.Property(x => x.MetaDescriptionAr).HasMaxLength(Len.MetaDescription);
    }

    public static void ConfigureLookup<T>(this EntityTypeBuilder<T> b, string table) where T : LookupEntity
    {
        b.ToTable(table);
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasMaxLength(Len.Code).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.NameEn).HasMaxLength(Len.Name).IsRequired();
        b.Property(x => x.NameAr).HasMaxLength(Len.Name).IsRequired();
    }

    /// <summary>Configures an En/Ar column pair with the same length and required-ness.</summary>
    public static void Bilingual<T>(this EntityTypeBuilder<T> b,
        Expression<Func<T, string?>> en, Expression<Func<T, string?>> ar,
        int? maxLength, bool required = false) where T : class
    {
        foreach (var p in new[] { en, ar })
        {
            var prop = b.Property(p);
            if (maxLength is int n) prop.HasMaxLength(n);
            prop.IsRequired(required);
        }
    }

    public static PropertyBuilder<TEnum> AsString<T, TEnum>(this EntityTypeBuilder<T> b,
        Expression<Func<T, TEnum>> p) where T : class
        => b.Property(p).HasConversion<string>().HasMaxLength(Len.Enum);
}
