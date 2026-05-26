using APBD_task8.Data;
using APBD_task8.DTOs;
using APBD_task8.Exceptions;
using APBD_task8.Models;
using APBD_task8.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Xml;

namespace APBD_task8.Services.Implementations
{
    public class SubmissionsService : ISubmissionsService
    {
        private readonly UniversityTasksDbContext _context;

        public SubmissionsService(UniversityTasksDbContext context)
        {
            _context = context;
        }

        public async Task<SubmissionDto> CreateSubmission(CreateSubmissionDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RepositoryUrl) || !dto.RepositoryUrl.StartsWith("https://"))
            {
                throw new ArgumentException("Repository URL must start with https");
            }

            var student = await _context.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudentId == dto.StudentId);

            int studentId = dto.StudentId;

            if (student == null)
            {
                throw new InvalidOperationException($"Student with id {studentId} doesnt exists");
            }

            if (!student.IsActive)
            {
                throw new ConflictException($"Student with id {studentId} is not active");
            }

            var assignment = await _context.Assignments
                .AsNoTracking()
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.AssignmentId == dto.AssignmentId);

            int assignmentId = dto.AssignmentId;

            if (assignment == null)
            {
                throw new InvalidOperationException($"Assignment with id {assignmentId} doesnt exists");
            }

            if (assignment.IsPublished == false)
            {
                throw new ConflictException($"Assignment with id {assignmentId} is not published");
            }

            var isEnrolled = await _context.Enrollments
           .AnyAsync(e =>
               e.StudentId == dto.StudentId &&
               e.CourseId == assignment.CourseId &&
               (e.Status == "Active" || e.Status == "Completed"));

            if (!isEnrolled)
            {
                throw new ConflictException($"Student with id {studentId} is not enroled in this course");
            }

            var alreadySubmitted = await _context.Submissions
                .AnyAsync(s =>
                    s.StudentId == dto.StudentId && s.AssignmentId == dto.AssignmentId);

            if (alreadySubmitted)
            {
                throw new ConflictException($"Student with id {studentId} has already submitted this assignment");
            }

            var submission = new Submission
            {
                StudentId = dto.StudentId,
                AssignmentId = dto.AssignmentId,
                RepositoryUrl = dto.RepositoryUrl,
                Status = assignment.isOverdue() ? "Late" : "Submitted",
                SubmittedAt = DateTime.UtcNow
            };

            _context.Submissions.Add(submission);

            await _context.SaveChangesAsync();

            return new SubmissionDto
            {
                SubmissionId = submission.SubmissionId,
                StudentId = submission.StudentId,
                AssignmentId = submission.AssignmentId,
                RepositoryUrl = submission.RepositoryUrl,
                Status = submission.Status,
            };
        }

        public async Task DeleteSubmission(int id)
        {
            var submission = await _context.Submissions
                .FirstOrDefaultAsync(s => s.SubmissionId == id);

            if (submission == null)
            {
                throw new InvalidOperationException($"Submission with id {id} does not exist");
            }

            if (submission.Status == "Graded")
            {
                throw new ArgumentException($"Cannot delete a graded submission with id {id}");
            }

            _context.Submissions.Remove(submission);

            await _context.SaveChangesAsync();
        }

        public async Task<SubmissionDto> GetSubmissionById(int id)
        {
            var submission = await _context.Submissions
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SubmissionId == id);

            if (submission == null)
            {
                throw new InvalidOperationException($"Submission with id {id} does not exist");
            }

            return new SubmissionDto
            {
                SubmissionId = submission.SubmissionId,
                StudentId = submission.StudentId,
                AssignmentId = submission.AssignmentId,
                RepositoryUrl = submission.RepositoryUrl,
                Status = submission.Status,
                Score = submission.Score,
                Feedback = submission.Feedback
            };
        }

        public async Task<SubmissionDto> GradeSubmission(int id, GradeSubmissionDto dto)
        {
            var submission = await _context.Submissions
                .Include(s => s.Assignment)
                .FirstOrDefaultAsync(s => s.SubmissionId == id);

            if (submission == null)
            {
                throw new InvalidOperationException($"Submission with id {id} does not exist");
            }

            if (dto.Score < 0 || dto.Score > submission.Assignment.MaxPoints)
            {
                throw new ArgumentException($"The grade value should be between [0, {submission.Assignment.MaxPoints}]");
            }

            submission.Status = "Graded";
            submission.Score = dto.Score;
            submission.Feedback = dto.Feedback;

            await _context.SaveChangesAsync();

            return new SubmissionDto
            {
                SubmissionId = submission.SubmissionId,
                StudentId = submission.StudentId,
                AssignmentId = submission.AssignmentId,
                RepositoryUrl = submission.RepositoryUrl,
                Status = submission.Status,
                Score = submission.Score,
                Feedback = submission.Feedback
            };
        }
    }
}
