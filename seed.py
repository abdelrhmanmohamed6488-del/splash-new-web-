# Generates SeedData.cs (EF HasData) and 02_seed.sql from one source so they never drift.
import sys
out_cs, out_sql = sys.argv[1], sys.argv[2]

service_categories = [
 (1,"LIFTING","lifting-equipment-inspection","Lifting Equipment Inspection, Testing & Certification","فحص واختبار واعتماد معدات الرفع","crane"),
 (2,"ENG_NDT","engineering-inspection-ndt","Engineering Inspection & Non-Destructive Testing (NDT)","الفحص الهندسي والاختبارات غير الإتلافية","ndt"),
 (3,"HSE","hse-consultancy","Occupational Health, Safety & Environmental Consultancy","استشارات الصحة والسلامة المهنية والبيئة","shield"),
 (4,"TRAINING","training-workshops","Professional Training & Technical Workshops","التدريب المهني وورش العمل الفنية","training"),
]
industries = [
 (1,"ports-maritime","Ports & Maritime","الموانئ والقطاع البحري","anchor"),
 (2,"oil-gas","Oil & Gas","النفط والغاز","oil"),
 (3,"construction-contracting","Construction & Contracting","الإنشاءات والمقاولات","construction"),
 (4,"manufacturing-industrial","Manufacturing & Industrial Facilities","التصنيع والمنشآت الصناعية","factory"),
 (5,"petrochemical","Petrochemical","البتروكيماويات","flask"),
 (6,"logistics-warehousing","Logistics & Warehousing","الخدمات اللوجستية والمستودعات","warehouse"),
 (7,"infrastructure-energy","Infrastructure & Energy","البنية التحتية والطاقة","energy"),
]
divisions = [
 (1,"Engineering Inspection Division","قسم الفحص الهندسي",2),
 (2,"Lifting Equipment Inspection & Certification Division","قسم فحص واعتماد معدات الرفع",1),
 (3,"Non-Destructive Testing Division","قسم الاختبارات غير الإتلافية",2),
 (4,"Occupational Health & Safety Consultancy Division","قسم استشارات الصحة والسلامة المهنية",3),
 (5,"Training & Professional Development Division","قسم التدريب والتطوير المهني",4),
 (6,"Technical Operations & Project Management","العمليات الفنية وإدارة المشاريع",None),
 (7,"Quality Management & Compliance","إدارة الجودة والامتثال",None),
]
inquiry_categories = [
 (1,"INSPECTION","Request an Inspection","طلب فحص",1),
 (2,"LOAD_TEST","Request Load Testing","طلب اختبار تحميل",1),
 (3,"CERTIFICATION","Request Equipment Certification","طلب اعتماد معدات",1),
 (4,"NDT","Request NDT Services","طلب خدمات الاختبارات غير الإتلافية",2),
 (5,"ENG_INSPECTION","Request Engineering Inspection","طلب فحص هندسي",2),
 (6,"HSE_CONSULTANCY","Request HSE Consultancy","طلب استشارات الصحة والسلامة والبيئة",3),
 (7,"HSE_PERSONNEL","Request HSE Personnel","طلب كوادر الصحة والسلامة والبيئة",3),
 (8,"CORP_TRAINING","Request Corporate Training","طلب تدريب للشركات",4),
 (9,"TECH_CONSULTATION","Request a Technical Consultation","طلب استشارة فنية",None),
 (10,"GENERAL","General Business Inquiry","استفسار عام",None),
]
delivery_methods = [
 (1,"CLASSROOM","Classroom-based sessions","جلسات في قاعات التدريب"),
 (2,"WORKSHOP","Practical workshops","ورش عمل تطبيقية"),
 (3,"ONSITE","On-site training","تدريب في موقع العميل"),
 (4,"DEMO","Demonstrations","عروض عملية"),
 (5,"CORPORATE","Customised corporate programmes","برامج مخصصة للشركات"),
]
pages = [
 (1,"home","","Home","الرئيسية"),
 (2,"about","about","About Us","من نحن"),
 (3,"services","services","Our Services","خدماتنا"),
 (4,"industries","industries","Industries We Serve","القطاعات التي نخدمها"),
 (5,"projects","projects","Projects & Experience","المشاريع والخبرات"),
 (6,"quality","quality-accreditations","Quality & Accreditations","الجودة والاعتمادات"),
 (7,"training","training","Training & Workshops","التدريب وورش العمل"),
 (8,"careers","careers","Careers","الوظائف"),
 (9,"news","news","News & Announcements","الأخبار والإعلانات"),
 (10,"contact","contact","Contact Us","اتصل بنا"),
 (11,"privacy","privacy-policy","Privacy Policy","سياسة الخصوصية"),
]
# home slug must be non-empty and unique
pages = [(i,k,(s or "home"),e,a) for i,k,s,e,a in pages]
roles = [(1,"Admin"),(2,"ContentEditor"),(3,"SalesCoordinator"),(4,"TrainingCoordinator"),(5,"HrOfficer")]
settings = [
 ("Company.Name","Company","Splash International","سبلاش إنترناشيونال"),
 ("Company.Tagline","Company","Engineering Excellence. Safety Without Compromise.","تميّز هندسي. سلامة بلا تهاون."),
 ("Company.Commitment","Company","Protecting People. Ensuring Safety. Delivering Confidence.","نحمي الأفراد. نضمن السلامة. نمنح الثقة."),
 ("Contact.Phone","Contact",None,None),
 ("Contact.Email","Contact",None,None),
 ("Contact.WhatsApp","Contact",None,None),
 ("Inquiry.NotifyEmail","Inquiry",None,None),
 ("Analytics.MeasurementId","Analytics",None,None),
 ("Upload.MaxFileSizeMb","Upload","20","20"),
 ("Upload.MaxFilesPerSubmission","Upload","10","10"),
 ("Upload.AllowedExtensions","Upload",".pdf,.jpg,.jpeg,.png,.docx,.xlsx",".pdf,.jpg,.jpeg,.png,.docx,.xlsx"),
]
social = [(1,"LinkedIn"),(2,"Facebook"),(3,"Instagram"),(4,"X"),(5,"YouTube")]

def cs(s):
    return "null" if s is None else '"' + s.replace("\\","\\\\").replace('"','\\"') + '"'
def sq(s):
    return "NULL" if s is None else "N'" + s.replace("'","''") + "'"
def num(v): return "null" if v is None else str(v)
def snum(v): return "NULL" if v is None else str(v)

C = []
C.append("""// <auto-generated> by gen/seed.py — edit the generator, not this file. Mirrors sql/02_seed.sql.
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Splash.Data.Entities;

namespace Splash.Data.Seed;

public static class SeedData
{
    private static readonly DateTime Seeded = new(2026, 11, 27, 0, 0, 0, DateTimeKind.Utc);

    public static void Apply(ModelBuilder b)
    {""")
C.append("        b.Entity<ServiceCategory>().HasData(")
C.append(",\n".join(f"            new ServiceCategory {{ Id = {i}, Code = {cs(c)}, Slug = {cs(s)}, NameEn = {cs(e)}, NameAr = {cs(a)}, IconKey = {cs(ic)}, SortOrder = {i}, IsPublished = true, PublishedAt = Seeded, CreatedAt = Seeded, CreatedBy = \"seed\" }}" for i,c,s,e,a,ic in service_categories) + ");\n")
C.append("        b.Entity<Industry>().HasData(")
C.append(",\n".join(f"            new Industry {{ Id = {i}, Slug = {cs(s)}, NameEn = {cs(e)}, NameAr = {cs(a)}, IconKey = {cs(ic)}, SortOrder = {i}, IsPublished = true, PublishedAt = Seeded, CreatedAt = Seeded, CreatedBy = \"seed\" }}" for i,s,e,a,ic in industries) + ");\n")
C.append("        b.Entity<Division>().HasData(")
C.append(",\n".join(f"            new Division {{ Id = {i}, NameEn = {cs(e)}, NameAr = {cs(a)}, ServiceCategoryId = {num(sc)}, SortOrder = {i}, IsPublished = true, CreatedAt = Seeded, CreatedBy = \"seed\" }}" for i,e,a,sc in divisions) + ");\n")
C.append("        b.Entity<InquiryCategory>().HasData(")
C.append(",\n".join(f"            new InquiryCategory {{ Id = {i}, Code = {cs(c)}, NameEn = {cs(e)}, NameAr = {cs(a)}, DefaultServiceCategoryId = {num(sc)}, SortOrder = {i}, IsActive = true }}" for i,c,e,a,sc in inquiry_categories) + ");\n")
C.append("        b.Entity<DeliveryMethod>().HasData(")
C.append(",\n".join(f"            new DeliveryMethod {{ Id = {i}, Code = {cs(c)}, NameEn = {cs(e)}, NameAr = {cs(a)}, SortOrder = {i}, IsActive = true }}" for i,c,e,a in delivery_methods) + ");\n")
C.append("        b.Entity<Page>().HasData(")
C.append(",\n".join(f"            new Page {{ Id = {i}, Key = {cs(k)}, Slug = {cs(s)}, TitleEn = {cs(e)}, TitleAr = {cs(a)}, SortOrder = {i}, IsPublished = true, PublishedAt = Seeded, CreatedAt = Seeded, CreatedBy = \"seed\" }}" for i,k,s,e,a in pages) + ");\n")
C.append("        b.Entity<SiteSetting>().HasData(")
C.append(",\n".join(f"            new SiteSetting {{ Key = {cs(k)}, Group = {cs(g)}, ValueEn = {cs(e)}, ValueAr = {cs(a)} }}" for k,g,e,a in settings) + ");\n")
C.append("        b.Entity<SocialLink>().HasData(")
C.append(",\n".join(f"            new SocialLink {{ Id = {i}, Platform = {cs(p)}, Url = \"https://\", SortOrder = {i}, IsActive = false }}" for i,p in social) + ");\n")
C.append("        b.Entity<IdentityRole<int>>().HasData(")
C.append(",\n".join(f"            new IdentityRole<int> {{ Id = {i}, Name = {cs(n)}, NormalizedName = {cs(n.upper())}, ConcurrencyStamp = \"seed-role-{i}\" }}" for i,n in roles) + ");\n")
C.append("    }\n}\n")
open(out_cs,"w",encoding="utf-8").write("\n".join(C))

S = ["-- Splash International website: lookup / reference seed data.",
     "-- Generated by gen/seed.py (same values as Seed/SeedData.cs). Safe to re-run: inserts only missing rows.",
     "SET NOCOUNT ON;","SET XACT_ABORT ON;","BEGIN TRANSACTION;",""]
def block(table, cols, rows, keycol="Id", identity=True):
    S.append(f"-- {table}")
    if identity: S.append(f"SET IDENTITY_INSERT dbo.{table} ON;")
    S.append(f"MERGE dbo.{table} AS t USING (VALUES")
    S.append(",\n".join("    (" + ", ".join(r) + ")" for r in rows))
    S.append(f") AS s ({', '.join('['+c+']' for c in cols)})")
    S.append(f"ON t.[{keycol}] = s.[{keycol}]")
    S.append(f"WHEN NOT MATCHED THEN INSERT ({', '.join('['+c+']' for c in cols)}) VALUES ({', '.join('s.['+c+']' for c in cols)});")
    if identity: S.append(f"SET IDENTITY_INSERT dbo.{table} OFF;")
    S.append("")
SEED="'2026-11-27T00:00:00'"
block("ServiceCategories",["Id","Code","Slug","NameEn","NameAr","IconKey","SortOrder","IsPublished","PublishedAt","CreatedAt","CreatedBy"],
 [[str(i),sq(c),sq(s),sq(e),sq(a),sq(ic),str(i),"1",SEED,SEED,"N'seed'"] for i,c,s,e,a,ic in service_categories])
block("Industries",["Id","Slug","NameEn","NameAr","IconKey","SortOrder","IsPublished","PublishedAt","CreatedAt","CreatedBy"],
 [[str(i),sq(s),sq(e),sq(a),sq(ic),str(i),"1",SEED,SEED,"N'seed'"] for i,s,e,a,ic in industries])
block("Divisions",["Id","NameEn","NameAr","ServiceCategoryId","SortOrder","IsPublished","CreatedAt","CreatedBy"],
 [[str(i),sq(e),sq(a),snum(sc),str(i),"1",SEED,"N'seed'"] for i,e,a,sc in divisions])
block("InquiryCategories",["Id","Code","NameEn","NameAr","DefaultServiceCategoryId","SortOrder","IsActive"],
 [[str(i),sq(c),sq(e),sq(a),snum(sc),str(i),"1"] for i,c,e,a,sc in inquiry_categories])
block("DeliveryMethods",["Id","Code","NameEn","NameAr","SortOrder","IsActive"],
 [[str(i),sq(c),sq(e),sq(a),str(i),"1"] for i,c,e,a in delivery_methods])
block("Pages",["Id","Key","Slug","TitleEn","TitleAr","SortOrder","IsPublished","PublishedAt","CreatedAt","CreatedBy"],
 [[str(i),sq(k),sq(s),sq(e),sq(a),str(i),"1",SEED,SEED,"N'seed'"] for i,k,s,e,a in pages])
block("SiteSettings",["Key","Group","ValueEn","ValueAr"],
 [[sq(k),sq(g),sq(e),sq(a)] for k,g,e,a in settings], keycol="Key", identity=False)
block("SocialLinks",["Id","Platform","Url","SortOrder","IsActive"],
 [[str(i),sq(p),"N'https://'",str(i),"0"] for i,p in social])
block("AspNetRoles",["Id","Name","NormalizedName","ConcurrencyStamp"],
 [[str(i),sq(n),sq(n.upper()),sq(f"seed-role-{i}")] for i,n in roles])
S.append("COMMIT TRANSACTION;")
open(out_sql,"w",encoding="utf-8").write("\n".join(S)+"\n")
