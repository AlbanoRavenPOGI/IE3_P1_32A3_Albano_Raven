using WebApi.Data;

namespace WebApi.DTO.Students
{
    public class CreateStudentRequest
    {
        public string? StudentName { get; set; }
        public string? StudentEmail { get; set; }
        public Gender StudentGender { get; set; }
    }
}