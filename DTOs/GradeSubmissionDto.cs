using System.ComponentModel.DataAnnotations;

namespace APBD_task8.DTOs
{
    public class GradeSubmissionDto
    {
        [Required]
        public int Score { get; set; }

        [Required]
        public string Feedback { get; set; } = null!;
    }
}
