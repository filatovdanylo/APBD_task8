using APBD_task8.DTOs;

namespace APBD_task8.Services.Interfaces
{
    public interface ISubmissionsService
    {
        Task<SubmissionDto> GetSubmissionById(int id);
        Task<SubmissionDto> CreateSubmission(CreateSubmissionDto dto);
        Task<SubmissionDto> GradeSubmission(int id, GradeSubmissionDto dto);
        Task DeleteSubmission(int id);
    }
}
