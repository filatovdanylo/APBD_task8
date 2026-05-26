using APBD_task8.DTOs;

namespace APBD_task8.Services.Interfaces
{
    public interface IStudentsService
    {
        Task<StudentDashboardDto?> GetStudentDashboardAsync(int studentId);

    }
}
