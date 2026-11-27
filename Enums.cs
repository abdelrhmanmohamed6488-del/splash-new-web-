namespace Splash.Data.Entities;

// All enums are stored as nvarchar (HasConversion<string>) so the database stays readable.
// The SQL script mirrors each list in a CHECK constraint; keep the two in sync.

public enum FilePurpose { Media, Document, ProjectAttachment, InquiryAttachment, Cv, Certificate }
public enum ScanStatus { Pending, Clean, Infected, Failed }

public enum NewsType { News, Announcement }
public enum DocumentCategory { CompanyProfile, Brochure, Certificate, Policy, Technical }
public enum AccreditationType { Certification, Accreditation, Membership, Qualification }
public enum ProjectMediaKind { Image, Document }

public enum CourseLevel { Awareness, Basic, Intermediate, Advanced }
public enum SessionStatus { Scheduled, Open, Full, Completed, Cancelled }
public enum RegistrationType { Individual, Corporate }
public enum RegistrationStatus { New, Confirmed, Waitlisted, Cancelled, Completed }

public enum EmploymentType { FullTime, PartTime, Contract, Internship }
public enum ApplicationStatus { New, Screening, Interview, Offered, Hired, Rejected, Withdrawn }

public enum InquiryStatus { New, InReview, Quoted, Won, Lost, Closed, Spam }
public enum AuditAction { Insert, Update, Delete }
