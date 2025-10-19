using Api_Start_EF_Task.DTOs.Teacher;

namespace Api_Start_EF_Task.Services.Interfaces
{
    public interface ITeacherService
    {
        Task<IEnumerable<TeacherDto>> GetAllAsync();
        Task CreateAsync(TeacherCreateDto model);
    }
}
