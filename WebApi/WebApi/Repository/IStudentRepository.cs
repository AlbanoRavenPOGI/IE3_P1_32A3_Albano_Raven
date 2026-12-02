using WebApi.Data;
using WebApi.DTO.Students;

namespace WebApi.Repository
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllStudentsAsync();
        Task<Student?> GetStudentByIdAsync(int id);
        Task<CreateStudentResponse> CreateStudentAsync(CreateStudentRequest request);
        Task<bool> UpdateStudentAsync(int id, CreateStudentRequest request);
        Task<bool> DeleteStudentAsync(int id);
    }
}