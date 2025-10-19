using Api_Start_EF_Task.DTOs.Student;
using Api_Start_EF_Task.DTOs.Teacher;
using Api_Start_EF_Task.Models;

namespace Api_Start_EF_Task.Services.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<IEnumerable<Student>> SearchAsync(string search);
        Task<StudentDto> GetByIdAsync(int id);
        Task CreateAsync(StudentCreateDto request);
        Task EditAsync(int id, StudentEditDto request);
        Task DeleteAsync(int id);
        Task<IEnumerable<StudentUIDto>> SortAsync(string sort);
    }
}
