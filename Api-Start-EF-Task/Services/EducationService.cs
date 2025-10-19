using Api_Start_EF_Task.Data;
using Api_Start_EF_Task.DTOs.Education;
using Api_Start_EF_Task.DTOs.Teacher;
using Api_Start_EF_Task.Helpers.Exceptions;
using Api_Start_EF_Task.Models;
using Api_Start_EF_Task.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Api_Start_EF_Task.Services
{
    public class EducationService : IEducationService
    {
        private readonly AppDbContext _context;
        public EducationService(AppDbContext context)
        {
            _context= context;
        }
        public async Task CreateAsync(EducationCreateDto model)
        {
           Education education = new()
           {
               Name = model.Name
           };
            await _context.Educations.AddAsync(education);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var education = await _context.Educations.FindAsync(id);
            if (education == null) throw new NotFoundException("Education not found");
            _context.Educations.Remove(education);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(int id, EducationEditDto request)
        {
            var education = await _context.Educations.FindAsync(id);
            if (education == null) throw new NotFoundException("Education not found");
            education.Name = request.Name;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<EducationDto>> GetAllAsync()
        {
            var educations = await _context.Educations.Include(e=>e.Teachers).Select(e => new EducationDto
            {
                Id = e.Id,
                Name = e.Name,
                Teachers = e.Teachers.Select(t=> new TeacherDto
                {
                    Id = t.Id,
                    FullName = t.FullName,
                    Age = t.Age
                }).ToList()
            }).ToListAsync();
            return educations;
        }

        public async Task<EducationDto> GetByIdAsync(int id)
        {
            var education = await _context.Educations.FindAsync(id);
            if (education == null) throw new NotFoundException("Education not found");
            return new EducationDto
            {
                Id = education.Id,
                Name = education.Name
            };
        }

        public async Task<IEnumerable<Education>> Search(string search)
        {
            return await _context.Educations.Where(e => e.Name.Contains(search)).ToListAsync();
        }
    }
}
