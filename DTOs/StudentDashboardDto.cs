namespace APBD_task8.DTOs
{
    public class StudentDashboardDto
    {
        public long StudentId { get; set; }
        public string IndexNumber { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public bool Active { get; set; }

        public List<EnrollmentDto> Enrollments { get; set; } = null!;
        public List<SubmissionDto> Submissions { get; set; } = null!;
    }
}
