using Api_Start_EF_Task.Data;
using Api_Start_EF_Task.DTOs.Teacher;
using Api_Start_EF_Task.Helpers.Exceptions;
using Api_Start_EF_Task.Models;
using Api_Start_EF_Task.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Api_Start_EF_Task.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly AppDbContext _context;
        public TeacherService(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateAsync(TeacherCreateDto model)
        {
            bool existEducation = await _context.Educations.AnyAsync(e => e.Id == model.EducationId);
            if (!existEducation) throw new NotFoundException("Education not found");

            await _context.Teachers.AddAsync(new Teacher
            {
                FullName = model.FullName,
                Age = model.Age,
                EducationId = model.EducationId
            });
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TeacherDto>> GetAllAsync()
        {
            return await _context.Teachers.Include(t=>t.Education).Select(t => new TeacherDto
            {
                Id = t.Id,
                FullName = t.FullName,
                Age = t.Age,
                EducationName = t.Education.Name
            }).ToListAsync();
        }   
    }
}
