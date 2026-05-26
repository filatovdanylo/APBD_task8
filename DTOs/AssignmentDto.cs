namespace APBD_task8.DTOs
{
    public class AssignmentDto
    {
        public long AssignmentId { get; set; }
        public string Title { get; set; } = null!;
        public DateTime DueDate { get; set; }
        public int MaxPoints { get; set; }
        public bool Published { get; set; }
        public int SubmissionCount { get; set; }
    }
}
