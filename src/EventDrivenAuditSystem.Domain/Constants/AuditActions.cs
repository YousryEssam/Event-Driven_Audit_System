namespace EventDrivenAuditSystem.Domain.Constants;

public static class AuditActions
{
    public static class Enrollment
    {
        public const string Enroll = "EnrollCourse";
        public const string Cancel = "CancelEnroll";
    }
    public static class Course
    {
        public const string Create = "CreateCourse";
        public const string Update = "UpdateCourse";
        public const string Delete = "DeleteCourse";
    }
}
