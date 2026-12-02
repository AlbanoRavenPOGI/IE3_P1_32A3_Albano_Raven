using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.DTO.Students;

namespace WebApi.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly SqliteDbContext _context;

        public StudentRepository(SqliteDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<CreateStudentResponse> CreateStudentAsync(CreateStudentRequest request)
        {
            var student = new Student
            {
                Name = request.StudentName,
                Email = request.StudentEmail,
                Gender = request.StudentGender
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return new CreateStudentResponse
            {
                Id = student.Id,
                Student = student.Name
            };
        }

        public async Task<bool> UpdateStudentAsync(int id, CreateStudentRequest request)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return false;
            }

            student.Name = request.StudentName;
            student.Email = request.StudentEmail;
            student.Gender = request.StudentGender;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return false;
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}