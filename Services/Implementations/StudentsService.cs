using APBD_task8.Data;
using APBD_task8.DTOs;
using APBD_task8.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Formats.Asn1;

namespace APBD_task8.Services.Implementations
{
    public class StudentsService : IStudentsService
    {
        private readonly UniversityTasksDbContext _context;

        public StudentsService(UniversityTasksDbContext context)
        {
            _context = context;
        }

        public async Task<StudentDashboardDto?> GetStudentDashboardAsync(int studentId)
        {
            var student = await _context.Students.AsNoTracking()
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .Include(s => s.Submissions)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student == null)
            {
                throw new InvalidOperationException($"Student with id {studentId} does not exist");
            }

            var dashboard = new StudentDashboardDto
            {
                StudentId = student.StudentId,
                IndexNumber = student.IndexNumber,
                FullName = student.FullName,
                Active = student.IsActive,

                Enrollments = student.Enrollments.Select(e => new EnrollmentDto
                {
                    EnrollmentId = e.EnrollmentId,
                    Status = e.Status,
                    EnrolledAt = e.EnrolledAt,
                    CourseName = e.Course.Name,
                    CouseCode = e.Course.Code
                }).ToList(),

                Submissions = student.Submissions.Select(s => new SubmissionDto
                {
                    SubmissionId = s.SubmissionId,
                    StudentId = s.StudentId,
                    AssignmentId = s.AssignmentId,
                    RepositoryUrl = s.RepositoryUrl,
                    Status = s.Status,
                    Score = s.Score,
                    Feedback = s.Feedback
                }).ToList()
            };

            return dashboard;
        }
    }
}
