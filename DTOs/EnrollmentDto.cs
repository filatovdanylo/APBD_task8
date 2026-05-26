namespace APBD_task8.DTOs
{
    public class EnrollmentDto
    {
        public int EnrollmentId { get; set; }
        public string Status { get; set; } = null!;
        public DateOnly EnrolledAt { get; set; }
        public string CourseName { get; set; } = null!;
        public string CouseCode { get; set; } = null!;
    }
}
