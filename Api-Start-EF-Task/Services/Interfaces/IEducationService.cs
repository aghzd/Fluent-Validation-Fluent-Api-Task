using Api_Start_EF_Task.DTOs.Education;
using Api_Start_EF_Task.Models;

namespace Api_Start_EF_Task.Services.Interfaces
{
    public interface IEducationService
    {
        Task CreateAsync(EducationCreateDto model);
        Task<IEnumerable<EducationDto>> GetAllAsync();
        Task<EducationDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task EditAsync(int id, EducationEditDto request);
        Task<IEnumerable<Education>> Search(string search);
    }
}
