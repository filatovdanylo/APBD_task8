using APBD_task8.DTOs;

namespace APBD_task8.Services.Interfaces
{
    public interface ICoursesService
    {
        Task<List<CourseDto>?> GetCoursesAsync(bool activeOnly);
        Task<List<AssignmentDto>?> GetCourseAssignmentsAsync(int courseId, bool publishedOnly);
    }
}
