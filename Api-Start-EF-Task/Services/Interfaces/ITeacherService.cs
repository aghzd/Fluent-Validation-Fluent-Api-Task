using Api_Start_EF_Task.DTOs.Education;
using Api_Start_EF_Task.DTOs.Teacher;
using Api_Start_EF_Task.Models;

namespace Api_Start_EF_Task.Services.Interfaces
{
    public interface ITeacherService
    {
        Task<IEnumerable<TeacherDto>> GetAllAsync();
        Task CreateAsync(TeacherCreateDto model);
        Task<TeacherDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task EditAsync(int id, TeacherEditDto request);
        Task<IEnumerable<Teacher>> SearchAsync(string search);
        Task<IEnumerable<TeacherUIDto>> SortAsync(string sort);
        Task<IEnumerable<TeacherUIDto>> FilterAsync(string name);
    }
}
