using Api_Start_EF_Task.DTOs.Education;

namespace Api_Start_EF_Task.Services.Interfaces
{
    public interface IEducationService
    {
        Task CreateAsync(EducationCreateDto model);
        Task<IEnumerable<EducationDto>> GetAllAsync();
        Task<EducationDto> GetByIdAsync(int id);
    }
}
