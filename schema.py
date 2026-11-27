# Generates sql/01_schema.sql. Mirrors the EF Core configurations in src/Splash.Data/Configurations.
import sys
out = sys.argv[1]

E = {  # enum CHECK lists (keep in sync with Entities/Enums.cs)
 "FilePurpose": "Media,Document,ProjectAttachment,InquiryAttachment,Cv,Certificate",
 "ScanStatus": "Pending,Clean,Infected,Failed",
 "NewsType": "News,Announcement",
 "DocumentCategory": "CompanyProfile,Brochure,Certificate,Policy,Technical",
 "AccreditationType": "Certification,Accreditation,Membership,Qualification",
 "ProjectMediaKind": "Image,Document",
 "CourseLevel": "Awareness,Basic,Intermediate,Advanced",
 "SessionStatus": "Scheduled,Open,Full,Completed,Cancelled",
 "RegistrationType": "Individual,Corporate",
 "RegistrationStatus": "New,Confirmed,Waitlisted,Cancelled,Completed",
 "EmploymentType": "FullTime,PartTime,Contract,Internship",
 "ApplicationStatus": "New,Screening,Interview,Offered,Hired,Rejected,Withdrawn",
 "InquiryStatus": "New,InReview,Quoted,Won,Lost,Closed,Spam",
 "AuditAction": "Insert,Update,Delete",
}

tables = []
class T:
    def __init__(s, name, comment=""):
        s.name, s.comment = name, comment
        s.cols, s.pk, s.fks, s.uq, s.ix, s.ck = [], None, [], [], [], []
        tables.append(s)
    def c(s, name, typ, null=True, default=None):
        s.cols.append((name, typ, null, default)); return s
    def bi(s, name, typ, null=True):
        s.c(name+"En", typ, null); s.c(name+"Ar", typ, null); return s
    def enum(s, name, enum, default=None, null=False):
        s.c(name, "nvarchar(30)", null, f"N'{default}'" if default else None)
        vals = ",".join("N'"+v+"'" for v in E[enum].split(","))
        s.ck.append((f"CK_{s.name}_{name}", f"[{name}] IN ({vals})")); return s
    def id(s): s.c("Id","int IDENTITY(1,1)",False); s.pk=["Id"]; return s
    def fk(s, col, ref, on_delete="NO ACTION", refcol="Id", index=True):
        s.fks.append((col, ref, refcol, on_delete))
        if index: s.ix.append(([col], None, False))
        return s
    def publishable(s):
        s.c("Slug","nvarchar(200)",False).c("IsPublished","bit",False,"0").c("PublishedAt","datetime2",True).c("SortOrder","int",False,"0")
        s.bi("MetaTitle","nvarchar(100)").bi("MetaDescription","nvarchar(300)")
        s.uq.append((["Slug"], "[IsDeleted] = 0")); s.ix.append((["IsPublished","SortOrder"],None,False)); return s
    def audit(s):
        s.c("CreatedAt","datetime2",False,"SYSUTCDATETIME()").c("CreatedBy","nvarchar(256)").c("UpdatedAt","datetime2").c("UpdatedBy","nvarchar(256)")
        s.c("IsDeleted","bit",False,"0").c("DeletedAt","datetime2").c("DeletedBy","nvarchar(256)").c("RowVersion","rowversion",False); return s
    def lookup(s):
        s.id().c("Code","nvarchar(50)",False).c("NameEn","nvarchar(200)",False).c("NameAr","nvarchar(200)",False)
        s.c("SortOrder","int",False,"0").c("IsActive","bit",False,"1"); s.uq.append((["Code"],None)); return s

NV=lambda n:f"nvarchar({n})"; MAX="nvarchar(max)"

# ---------- Identity (ASP.NET Core Identity, int keys) ----------
t=T("AspNetRoles","Identity roles: Admin, ContentEditor, SalesCoordinator, TrainingCoordinator, HrOfficer")
t.id().c("Name",NV(256)).c("NormalizedName",NV(256)).c("ConcurrencyStamp",MAX)
t.uq.append((["NormalizedName"],"[NormalizedName] IS NOT NULL"))
t=T("AspNetUsers","CMS / admin users")
t.id().c("FullName",NV(150),False).c("IsActive","bit",False,"1").c("PreferredLanguage","char(2)",False,"'en'")
t.c("CreatedAt","datetime2",False,"SYSUTCDATETIME()").c("LastLoginAt","datetime2")
for n,ty,nl in [("UserName",NV(256),True),("NormalizedUserName",NV(256),True),("Email",NV(256),True),("NormalizedEmail",NV(256),True),
  ("EmailConfirmed","bit",False),("PasswordHash",MAX,True),("SecurityStamp",MAX,True),("ConcurrencyStamp",MAX,True),
  ("PhoneNumber",MAX,True),("PhoneNumberConfirmed","bit",False),("TwoFactorEnabled","bit",False),("LockoutEnd","datetimeoffset",True),
  ("LockoutEnabled","bit",False),("AccessFailedCount","int",False)]:
    t.c(n,ty,nl)
t.uq.append((["NormalizedUserName"],"[NormalizedUserName] IS NOT NULL")); t.ix.append((["NormalizedEmail"],None,False))
t=T("AspNetRoleClaims"); t.id().c("RoleId","int",False).c("ClaimType",MAX).c("ClaimValue",MAX).fk("RoleId","AspNetRoles","CASCADE")
t=T("AspNetUserClaims"); t.id().c("UserId","int",False).c("ClaimType",MAX).c("ClaimValue",MAX).fk("UserId","AspNetUsers","CASCADE")
t=T("AspNetUserLogins"); t.c("LoginProvider",NV(450),False).c("ProviderKey",NV(450),False).c("ProviderDisplayName",MAX).c("UserId","int",False)
t.pk=["LoginProvider","ProviderKey"]; t.fk("UserId","AspNetUsers","CASCADE")
t=T("AspNetUserRoles"); t.c("UserId","int",False).c("RoleId","int",False); t.pk=["UserId","RoleId"]
t.fk("UserId","AspNetUsers","CASCADE",index=False).fk("RoleId","AspNetRoles","CASCADE")
t=T("AspNetUserTokens"); t.c("UserId","int",False).c("LoginProvider",NV(450),False).c("Name",NV(450),False).c("Value",MAX)
t.pk=["UserId","LoginProvider","Name"]; t.fk("UserId","AspNetUsers","CASCADE",index=False)

# ---------- Files ----------
t=T("StoredFiles","Every upload. Guid key used in download URLs, private files served only via an authorised endpoint.")
t.c("Id","uniqueidentifier",False,"NEWSEQUENTIALID()"); t.pk=["Id"]
t.c("OriginalFileName",NV(255),False).c("StorageKey",NV(500),False).c("ContentType",NV(100),False).c("SizeBytes","bigint",False)
t.c("Sha256","char(64)",False).enum("Purpose","FilePurpose").c("IsPublic","bit",False,"0").enum("ScanStatus","ScanStatus","Pending")
t.bi("AltText",NV(250)).c("Width","int").c("Height","int").c("UploadedAt","datetime2",False,"SYSUTCDATETIME()").c("UploadedBy",NV(256))
t.c("IsDeleted","bit",False,"0").c("DeletedAt","datetime2").c("DeletedBy",NV(256))
t.uq.append((["StorageKey"],None)); t.ix += [(["Sha256"],None,False),(["Purpose"],None,False)]
t.ck.append(("CK_StoredFiles_SizeBytes","[SizeBytes] > 0"))

# ---------- Services & industries ----------
t=T("ServiceCategories","The four principal service divisions")
t.id().c("Code",NV(50),False).c("NameEn",NV(200),False).c("NameAr",NV(200),False).bi("Summary",NV(1000)).bi("Body",MAX)
t.c("IconKey",NV(50)).c("CoverImageId","uniqueidentifier").fk("CoverImageId","StoredFiles").publishable().audit()
t.uq.append((["Code"],None))
t=T("Services","Individual services (one page each), e.g. Tower Cranes Inspection")
t.id().c("CategoryId","int",False).c("NameEn",NV(200),False).c("NameAr",NV(200),False).bi("Summary",NV(1000)).bi("Body",MAX)
t.c("IconKey",NV(50)).c("CoverImageId","uniqueidentifier").c("IsFeatured","bit",False,"0").publishable().audit()
t.fk("CategoryId","ServiceCategories",index=False).fk("CoverImageId","StoredFiles"); t.ix.append((["CategoryId","SortOrder"],None,False))
t=T("Industries","Industries we serve")
t.id().c("NameEn",NV(200),False).c("NameAr",NV(200),False).bi("Summary",NV(1000)).bi("Body",MAX)
t.c("IconKey",NV(50)).c("CoverImageId","uniqueidentifier").fk("CoverImageId","StoredFiles").publishable().audit()
t=T("ServiceIndustries","M-N services highlighted per industry")
t.c("ServiceId","int",False).c("IndustryId","int",False).c("SortOrder","int",False,"0"); t.pk=["ServiceId","IndustryId"]
t.fk("ServiceId","Services","CASCADE",index=False).fk("IndustryId","Industries","CASCADE")

# ---------- CMS ----------
t=T("Pages","Fixed site pages looked up by Key")
t.id().c("Key",NV(50),False).c("TitleEn",NV(200),False).c("TitleAr",NV(200),False).bi("Subtitle",NV(1000)).bi("Body",MAX)
t.c("HeroImageId","uniqueidentifier").fk("HeroImageId","StoredFiles").publishable().audit(); t.uq.append((["Key"],None))
t=T("ContentBlocks","Repeating page items: values, why-choose points, approach steps, stats")
t.id().c("PageId","int",False).c("GroupKey",NV(50),False).c("TitleEn",NV(200),False).c("TitleAr",NV(200),False).bi("Body",NV(4000))
t.c("IconKey",NV(50)).c("ImageId","uniqueidentifier").c("LinkUrl",NV(500)).c("SortOrder","int",False,"0").c("IsPublished","bit",False,"1").audit()
t.fk("PageId","Pages","CASCADE",index=False).fk("ImageId","StoredFiles"); t.ix.append((["PageId","GroupKey","SortOrder"],None,False))
t=T("Divisions","Organisational divisions (About page)")
t.id().c("NameEn",NV(200),False).c("NameAr",NV(200),False).bi("Description",NV(4000)).bi("Responsibilities",NV(4000))
t.c("ServiceCategoryId","int").c("SortOrder","int",False,"0").c("IsPublished","bit",False,"1").audit()
t.fk("ServiceCategoryId","ServiceCategories"); t.ix.append((["SortOrder"],None,False))
t=T("NewsPosts","News and company announcements")
t.id().enum("Type","NewsType").c("TitleEn",NV(200),False).c("TitleAr",NV(200),False).bi("Excerpt",NV(1000)).bi("Body",MAX)
t.c("CoverImageId","uniqueidentifier").c("IsFeatured","bit",False,"0").publishable().audit().fk("CoverImageId","StoredFiles")
t.ix.append((["IsPublished","PublishedAt DESC"],None,False))
t=T("Documents","Downloadable company profile and approved technical documents")
t.id().enum("Category","DocumentCategory").c("TitleEn",NV(200),False).c("TitleAr",NV(200),False).bi("Description",NV(1000))
t.c("FileEnId","uniqueidentifier").c("FileArId","uniqueidentifier").c("IsPublished","bit",False,"0").c("SortOrder","int",False,"0").c("DownloadCount","int",False,"0").audit()
t.fk("FileEnId","StoredFiles").fk("FileArId","StoredFiles"); t.ix.append((["Category","IsPublished","SortOrder"],None,False))
t.ck.append(("CK_Documents_HasFile","[FileEnId] IS NOT NULL OR [FileArId] IS NOT NULL"))
t=T("Accreditations","Certifications, accreditations, memberships, qualifications")
t.id().enum("Type","AccreditationType").c("NameEn",NV(200),False).c("NameAr",NV(200),False).c("StandardCode",NV(50)).c("IssuingBody",NV(200))
t.c("CertificateNumber",NV(100)).bi("Scope",NV(4000)).c("IssuedOn","date").c("ExpiresOn","date").c("LogoId","uniqueidentifier").c("CertificateFileId","uniqueidentifier")
t.c("IsPublished","bit",False,"0").c("SortOrder","int",False,"0").audit().fk("LogoId","StoredFiles").fk("CertificateFileId","StoredFiles")
t.ix += [(["Type","IsPublished","SortOrder"],None,False),(["ExpiresOn"],None,False)]
t.ck.append(("CK_Accreditations_Dates","[ExpiresOn] IS NULL OR [IssuedOn] IS NULL OR [ExpiresOn] >= [IssuedOn]"))
t=T("Offices","Office locations for Contact and Google Maps")
t.id().c("NameEn",NV(200),False).c("NameAr",NV(200),False).bi("Address",NV(1000)).c("City",NV(100)).c("CountryCode","char(2)")
t.c("Phone",NV(30)).c("Email",NV(256)).c("WhatsAppNumber",NV(30)).c("Latitude","decimal(9,6)").c("Longitude","decimal(9,6)").c("MapEmbedUrl",NV(2000))
t.c("IsHeadOffice","bit",False,"0").c("SortOrder","int",False,"0").audit()
t.uq.append((["IsHeadOffice"],"[IsHeadOffice] = 1 AND [IsDeleted] = 0"))
t=T("SocialLinks"); t.id().c("Platform",NV(50),False).c("Url",NV(500),False).c("SortOrder","int",False,"0").c("IsActive","bit",False,"1"); t.uq.append((["Platform"],None))
t=T("SiteSettings","Key/value settings")
t.c("Key",NV(100),False).c("Group",NV(50),False).bi("Value",NV(2000)).c("UpdatedAt","datetime2").c("UpdatedBy",NV(256)); t.pk=["Key"]; t.ix.append((["Group"],None,False))

# ---------- Projects ----------
t=T("Projects","Project portfolio (spec section 6)")
t.id().c("TitleEn",NV(200),False).c("TitleAr",NV(200),False).c("ClientName",NV(200)).c("IsClientNamePublic","bit",False,"0").c("IndustryId","int")
t.bi("Location",NV(200)).c("CountryCode","char(2)").bi("ScopeOfWork",MAX).bi("EquipmentCovered",NV(4000)).bi("TechnicalActivities",NV(4000))
t.c("StartedOn","date").c("CompletedOn","date").bi("CompletionNote",NV(200)).c("CoverImageId","uniqueidentifier").c("IsFeatured","bit",False,"0")
t.publishable().audit().fk("IndustryId","Industries").fk("CoverImageId","StoredFiles")
t.ix.append((["IsPublished","IsFeatured","CompletedOn"],None,False))
t.ck.append(("CK_Projects_Dates","[CompletedOn] IS NULL OR [StartedOn] IS NULL OR [CompletedOn] >= [StartedOn]"))
t=T("ProjectServices","M-N services provided on a project")
t.c("ProjectId","int",False).c("ServiceId","int",False); t.pk=["ProjectId","ServiceId"]
t.fk("ProjectId","Projects","CASCADE",index=False).fk("ServiceId","Services","CASCADE")
t=T("ProjectMedia","Project gallery images and publishable documents")
t.id().c("ProjectId","int",False).c("FileId","uniqueidentifier",False).enum("Kind","ProjectMediaKind").bi("Caption",NV(300))
t.c("IsPublic","bit",False,"1").c("SortOrder","int",False,"0").fk("ProjectId","Projects","CASCADE",index=False).fk("FileId","StoredFiles")
t.ix.append((["ProjectId","SortOrder"],None,False))

# ---------- Training ----------
t=T("DeliveryMethods","Classroom, workshop, on-site, demonstration, corporate"); t.lookup()
t=T("TrainingCourses","Training programmes")
t.id().c("Code",NV(20),False).c("TitleEn",NV(200),False).c("TitleAr",NV(200),False).bi("Summary",NV(1000)).bi("Description",MAX)
t.bi("Objectives",NV(4000)).bi("TargetAudience",NV(1000)).c("DurationHours","decimal(5,1)").enum("Level","CourseLevel")
t.c("HasCompletionCertificate","bit",False,"1").c("IsRegistrationOpen","bit",False,"1").c("IsFeatured","bit",False,"0").c("CoverImageId","uniqueidentifier")
t.publishable().audit().fk("CoverImageId","StoredFiles"); t.uq.append((["Code"],"[IsDeleted] = 0"))
t.ck.append(("CK_TrainingCourses_Duration","[DurationHours] IS NULL OR [DurationHours] > 0"))
t=T("TrainingCourseDeliveryMethods","M-N how a course can be delivered")
t.c("CourseId","int",False).c("DeliveryMethodId","int",False); t.pk=["CourseId","DeliveryMethodId"]
t.fk("CourseId","TrainingCourses","CASCADE",index=False).fk("DeliveryMethodId","DeliveryMethods","CASCADE")
t=T("TrainingSessions","Scheduled public runs of a course")
t.id().c("CourseId","int",False).c("DeliveryMethodId","int",False).c("StartsOn","date",False).c("EndsOn","date",False)
t.c("LanguageCode","varchar(4)",False,"'en'").bi("Location",NV(200)).c("Capacity","int",False).c("Fee","decimal(18,2)").c("CurrencyCode","char(3)")
t.enum("Status","SessionStatus","Scheduled").audit().fk("CourseId","TrainingCourses",index=False).fk("DeliveryMethodId","DeliveryMethods")
t.ix += [(["CourseId","StartsOn"],None,False),(["Status","StartsOn"],None,False)]
t.ck += [("CK_TrainingSessions_Dates","[EndsOn] >= [StartsOn]"),("CK_TrainingSessions_Capacity","[Capacity] > 0"),
         ("CK_TrainingSessions_Fee","[Fee] IS NULL OR [Fee] >= 0"),("CK_TrainingSessions_Language","[LanguageCode] IN ('en','ar','both')")]
t=T("TrainingRegistrations","Online training registration / corporate training request")
t.id().c("ReferenceNo","varchar(20)",False).c("CourseId","int",False).c("SessionId","int").enum("Type","RegistrationType")
t.c("CompanyName",NV(200)).c("ContactPerson",NV(150),False).c("Email",NV(256),False).c("Phone",NV(30),False).c("ParticipantsCount","int",False,"1")
t.c("PreferredDeliveryMethodId","int").c("PreferredDate","date").c("Location",NV(200)).c("Notes",NV(4000)).c("PreferredLanguage","char(2)",False,"'en'")
t.enum("Status","RegistrationStatus","New").c("InternalNotes",MAX).c("ConsentGiven","bit",False,"0").c("SubmittedIp","varchar(45)").audit()
t.fk("CourseId","TrainingCourses").fk("SessionId","TrainingSessions").fk("PreferredDeliveryMethodId","DeliveryMethods")
t.uq.append((["ReferenceNo"],None)); t.ix += [(["Status","CreatedAt"],None,False),(["Email"],None,False)]
t.ck += [("CK_TrainingRegistrations_Participants","[ParticipantsCount] BETWEEN 1 AND 500"),("CK_TrainingRegistrations_Language","[PreferredLanguage] IN ('en','ar')")]
t=T("TrainingParticipants","Named participants of a registration")
t.id().c("RegistrationId","int",False).c("FullName",NV(150),False).c("JobTitle",NV(150)).c("Email",NV(256)).c("Phone",NV(30)).c("Attended","bit")
t.fk("RegistrationId","TrainingRegistrations","CASCADE")

# ---------- Careers ----------
t=T("JobVacancies","Open positions")
t.id().c("ReferenceCode","varchar(20)",False).c("TitleEn",NV(200),False).c("TitleAr",NV(200),False).c("DivisionId","int").bi("Location",NV(200))
t.enum("EmploymentType","EmploymentType").c("MinExperienceYears","int").bi("Description",MAX).bi("Requirements",MAX).c("ClosingOn","date")
t.publishable().audit().fk("DivisionId","Divisions"); t.uq.append((["ReferenceCode"],"[IsDeleted] = 0")); t.ix.append((["IsPublished","ClosingOn"],None,False))
t.ck.append(("CK_JobVacancies_Experience","[MinExperienceYears] IS NULL OR [MinExperienceYears] BETWEEN 0 AND 50"))
t=T("JobApplications","Applications with CV. VacancyId NULL = general recruitment inquiry")
t.id().c("ReferenceNo","varchar(20)",False).c("VacancyId","int").c("FullName",NV(150),False).c("Email",NV(256),False).c("Phone",NV(30),False)
t.c("CurrentJobTitle",NV(150)).c("YearsExperience","int").c("LinkedInUrl",NV(500)).c("CoverLetter",NV(4000)).c("CvFileId","uniqueidentifier",False)
t.enum("Status","ApplicationStatus","New").c("InternalNotes",MAX).c("ConsentGiven","bit",False,"0").c("SubmittedIp","varchar(45)").audit()
t.fk("VacancyId","JobVacancies",index=False).fk("CvFileId","StoredFiles"); t.uq.append((["ReferenceNo"],None))
t.ix += [(["VacancyId","Status"],None,False),(["Email"],None,False)]
t.ck.append(("CK_JobApplications_Experience","[YearsExperience] IS NULL OR [YearsExperience] BETWEEN 0 AND 60"))

# ---------- Inquiries ----------
t=T("InquiryCategories","The ten business inquiry categories"); t.lookup(); t.c("DefaultServiceCategoryId","int").fk("DefaultServiceCategoryId","ServiceCategories")
t=T("Inquiries","RFQ / contact inquiries")
t.id().c("ReferenceNo","varchar(20)",False).c("CategoryId","int",False).c("ServiceId","int").c("CompanyName",NV(200),False).c("ContactPerson",NV(150),False)
t.c("Email",NV(256),False).c("Phone",NV(30),False).c("Location",NV(200)).c("CountryCode","char(2)").c("ProjectDetails",NV(4000)).c("EquipmentDetails",NV(4000))
t.c("AdditionalRequirements",NV(4000)).c("PreferredLanguage","char(2)",False,"'en'").c("SourceUrl",NV(500)).enum("Status","InquiryStatus","New")
t.c("AssignedToUserId","int").c("InternalNotes",MAX).c("ConsentGiven","bit",False,"0").c("SubmittedIp","varchar(45)").c("UserAgent",NV(500)).audit()
t.fk("CategoryId","InquiryCategories").fk("ServiceId","Services").fk("AssignedToUserId","AspNetUsers")
t.uq.append((["ReferenceNo"],None)); t.ix += [(["Status","CreatedAt DESC"],None,False),(["Email"],None,False)]
t.ck.append(("CK_Inquiries_Language","[PreferredLanguage] IN ('en','ar')"))
t=T("InquiryAttachments","Files attached to an inquiry")
t.id().c("InquiryId","int",False).c("FileId","uniqueidentifier",False).fk("InquiryId","Inquiries","CASCADE",index=False).fk("FileId","StoredFiles")
t.uq.append((["InquiryId","FileId"],None))

# ---------- System ----------
t=T("AuditLogs","Row-level change history written by AppDbContext")
t.c("Id","bigint IDENTITY(1,1)",False); t.pk=["Id"]
t.c("TableName",NV(128),False).c("RecordKey",NV(100),False).enum("Action","AuditAction").c("ChangesJson",MAX).c("UserName",NV(256)).c("IpAddress","varchar(45)")
t.c("OccurredAt","datetime2",False,"SYSUTCDATETIME()"); t.ix += [(["TableName","RecordKey"],None,False),(["OccurredAt"],None,False)]

# ---------- emit ----------
L=["/* =====================================================================",
   "   Splash International corporate website - SQL Server schema",
   "   Generated by tools/schema.py from the same model as src/Splash.Data.",
   "   Target: SQL Server 2019+ / Azure SQL. All datetimes are UTC.",
   "   Run on an empty database, then run 02_seed.sql.",
   "   ===================================================================== */",
   "SET NOCOUNT ON;","SET XACT_ABORT ON;","BEGIN TRANSACTION;",""]
for t in tables:
    L.append(f"-- {t.name}" + (f": {t.comment}" if t.comment else ""))
    L.append(f"CREATE TABLE dbo.[{t.name}] (")
    body=[]
    for n,ty,nl,df in t.cols:
        s=f"    [{n}] {ty} {'NULL' if nl else 'NOT NULL'}"
        if df: s+=f" CONSTRAINT [DF_{t.name}_{n}] DEFAULT ({df})"
        body.append(s)
    body.append(f"    CONSTRAINT [PK_{t.name}] PRIMARY KEY CLUSTERED ({', '.join('['+c+']' for c in t.pk)})")
    for col,ref,refcol,od in t.fks:
        body.append(f"    CONSTRAINT [FK_{t.name}_{ref}_{col}] FOREIGN KEY ([{col}]) REFERENCES dbo.[{ref}] ([{refcol}]) ON DELETE {od}")
    for name,expr in t.ck:
        body.append(f"    CONSTRAINT [{name}] CHECK ({expr})")
    L.append(",\n".join(body)); L.append(");")
    for cols,flt in t.uq:
        nm="UQ_"+t.name+"_"+"_".join(cols)
        L.append(f"CREATE UNIQUE INDEX [{nm}] ON dbo.[{t.name}] ({', '.join('['+c+']' for c in cols)})" + (f" WHERE {flt}" if flt else "") + ";")
    seen=set()
    for cols,flt,_ in t.ix:
        names=[c.split()[0] for c in cols]
        if tuple(names) in seen: continue
        seen.add(tuple(names))
        nm="IX_"+t.name+"_"+"_".join(names)
        L.append(f"CREATE INDEX [{nm}] ON dbo.[{t.name}] ({', '.join('['+c.split()[0]+']'+(' DESC' if c.endswith('DESC') else '') for c in cols)});")
    L.append("")
L.append("COMMIT TRANSACTION;")
open(out,"w",encoding="utf-8").write("\n".join(L)+"\n")
print(len(tables),"tables")

# ---------- data dictionary (markdown) ----------
if len(sys.argv) > 2:
    D=["# Splash website: data dictionary","","Generated by `tools/schema.py` with `sql/01_schema.sql`. Types are SQL Server types. All `datetime2` values are UTC.",""]
    D.append("Audit columns on every business table (marked *audit* below): `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`, `DeletedBy`, `RowVersion`.")
    D.append("Publishable columns (marked *publish*): `Slug` (unique among live rows), `IsPublished`, `PublishedAt`, `SortOrder`, `MetaTitleEn/Ar`, `MetaDescriptionEn/Ar`.")
    D.append("")
    AUD={"CreatedAt","CreatedBy","UpdatedAt","UpdatedBy","IsDeleted","DeletedAt","DeletedBy","RowVersion"}
    PUB={"Slug","IsPublished","PublishedAt","SortOrder","MetaTitleEn","MetaTitleAr","MetaDescriptionEn","MetaDescriptionAr"}
    for t in tables:
        if t.name.startswith("AspNet") and t.name not in ("AspNetUsers","AspNetRoles"): continue
        names={c[0] for c in t.cols}
        D.append(f"## {t.name}"); 
        if t.comment: D.append(t.comment)
        tags=[]
        if AUD<=names: tags.append("*audit*")
        if {"Slug","MetaTitleEn"}<=names: tags.append("*publish*")
        if tags: D.append("Includes " + " and ".join(tags) + " columns.")
        D.append(""); D.append("| Column | Type | Null | Key | Notes |"); D.append("|---|---|---|---|---|")
        fkmap={c:(r,od) for c,r,_,od in t.fks}
        uqcols={cols[0] for cols,_ in t.uq if len(cols)==1}
        for n,ty,nl,df in t.cols:
            if n in AUD and AUD<=names: continue
            if n in PUB and {"Slug","MetaTitleEn"}<=names: continue
            if t.name=="AspNetUsers" and n not in ("Id","FullName","IsActive","PreferredLanguage","CreatedAt","LastLoginAt","UserName","Email"): continue
            key=[]
            if n in t.pk: key.append("PK")
            if n in fkmap: key.append(f"FK → {fkmap[n][0]}")
            if n in uqcols: key.append("UQ")
            notes=[]
            if n in fkmap: notes.append("on delete " + fkmap[n][1].lower())
            if df: notes.append(f"default {df}")
            for cn,expr in t.ck:
                if f"[{n}]" in expr: notes.append(f"check: {expr}".replace("|","\\|")); break
            D.append(f"| {n} | {ty.replace(' IDENTITY(1,1)',' identity')} | {'Y' if nl else 'N'} | {', '.join(key)} | {'; '.join(notes)} |")
        D.append("")
    D.append("Other ASP.NET Core Identity tables (AspNetUserRoles, AspNetUserClaims, AspNetUserLogins, AspNetUserTokens, AspNetRoleClaims) use the standard Identity layout with int keys and cascade from their user or role.")
    open(sys.argv[2],"w",encoding="utf-8").write("\n".join(D)+"\n")
