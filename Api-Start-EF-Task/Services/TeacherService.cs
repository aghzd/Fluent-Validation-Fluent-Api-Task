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

        public async Task DeleteAsync(int id)
        {
           var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null) throw new NotFoundException("Teacher not found");

            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(int id, TeacherEditDto request)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null) throw new NotFoundException("Teacher not found");

            bool existEducation = await _context.Educations.AnyAsync(e => e.Id == teacher.EducationId);
            if (!existEducation) throw new NotFoundException("Education not found");

            teacher.FullName = request.FullName;
            teacher.Age = request.Age;
            teacher.EducationId = request.EducationId;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TeacherUIDto>> FilterAsync(string name)
        {
            var teacher = await _context.Teachers.Select(c => new TeacherUIDto
            {
                FullName = c.FullName,
                Age = c.Age,
                EducationName = c.Education.Name
            }).Where(c => c.EducationName.Contains(name)).ToListAsync();
            if (teacher == null) throw new NotFoundException("Teacher not found");
            return teacher;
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

        public async Task<TeacherDto> GetByIdAsync(int id)
        {

            var teacher = await _context.Teachers.Select(c => new TeacherDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Age = c.Age,
                EducationName = c.Education.Name
            }).FirstOrDefaultAsync(c => c.Id == id);
            if (teacher == null) throw new NotFoundException("Teacher not found");
            return teacher;
        }

        public  async Task<IEnumerable<Teacher>> SearchAsync(string search)
        {
            var teachers = await _context.Teachers.Where(t => t.FullName.Contains(search)).ToListAsync();
            return teachers;
        }

        public async Task<IEnumerable<TeacherUIDto>> SortAsync(string sort)
        {
            if (sort.Trim().ToLower() == "asc")
            {
                var teachers = await _context.Teachers.OrderBy(c => c.Age)
                    .Select(c => new TeacherUIDto
                    {
                        FullName = c.FullName,
                        Age = c.Age,
                        EducationName = c.Education.Name
                    }).ToListAsync();
                return teachers;
            }
            if (sort.Trim().ToLower() == "desc")
            {
                var teachers = await _context.Teachers.OrderByDescending(c => c.Age)
                   .Select(c => new TeacherUIDto
                   {
                       FullName = c.FullName,
                       Age = c.Age,
                       EducationName = c.Education.Name
                   }).ToListAsync();
                return teachers;
            }
            return await _context.Teachers
                    .Select(c => new TeacherUIDto
                    {
                        FullName = c.FullName,
                        Age = c.Age,
                        EducationName = c.Education.Name
                    }).ToListAsync();
        }
    }
}
