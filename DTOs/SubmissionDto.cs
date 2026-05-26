namespace APBD_task8.DTOs
{
    public class SubmissionDto
    {
        public long SubmissionId { get; set; }

        public long StudentId { get; set; }
        public long AssignmentId { get; set; }

        public string RepositoryUrl { get; set; } = null!;
        public string Status { get; set; } = null!;

        public int? Score { get; set; }
        public string? Feedback { get; set; } = null;
    }
}
