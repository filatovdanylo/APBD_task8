using APBD_task8.Data;
using APBD_task8.DTOs;
using APBD_task8.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APBD_task8.Services.Implementations
{
    public class CoursesService : ICoursesService
    {

        private readonly UniversityTasksDbContext _context;

        public CoursesService(UniversityTasksDbContext context)
        {
            _context = context;
        }

        public async Task<List<AssignmentDto>?> GetCourseAssignmentsAsync(int courseId, bool publishedOnly)
        {
            bool courseExists = await _context.Courses.AnyAsync(c => c.CourseId == courseId);

            if (!courseExists)
            {
                throw new InvalidOperationException($"Course with id {courseId} does not exist");
            }

            return await _context.Assignments.AsNoTracking()
                .Where(a => a.CourseId == courseId && (!publishedOnly || a.IsPublished))
                .Select(a => new AssignmentDto
                {
                    AssignmentId = a.AssignmentId,
                    Title = a.Title,
                    DueDate = a.DueDate,
                    MaxPoints = a.MaxPoints,
                    Published = a.IsPublished,
                    SubmissionCount = a.Submissions.Count()
                }).ToListAsync();
        }

        public async Task<List<CourseDto>?> GetCoursesAsync(bool activeOnly)
        {
            var courses = await _context.Courses
                .AsNoTracking()
                .Where(c => !activeOnly && c.IsActive)
                .Select(c => new CourseDto
                {
                    CourseId = c.CourseId,
                    Code = c.Code,
                    Name = c.Name,
                    Credits = c.Credits,
                    AssignmentCount = c.Assignments.Count()
                }).ToListAsync();

            if (courses.Count == 0)
            {
                return null;
            }

            return courses;
        }
    }
}
