using Api_Start_EF_Task.Data;
using Api_Start_EF_Task.DTOs.Student;
using Api_Start_EF_Task.Models;
using Api_Start_EF_Task.Services.Interfaces;
using Azure.Core;
using Microsoft.EntityFrameworkCore;

namespace Api_Start_EF_Task.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        public StudentService(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateAsync(StudentCreateDto request)
        {
            Student student = new Student
            {
                FullName = request.FullName,
                Email = request.Email,
                Adress = request.Adress,
                Age = request.Age
            };
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }


        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            var response = await _context.Students.Select(s => new StudentDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email,
                Adress = s.Adress,
                Age = s.Age
            }).OrderByDescending(m => m.Id).ToListAsync();
            return response;
        }

        public async Task<StudentDto> GetByIdAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            var response = new StudentDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                Adress = student.Adress,
                Age = student.Age
            };
            return response;
        }

        public async Task<IEnumerable<Student>> SearchAsync(string search)
        {
            var response = await _context.Students.Where(s => s.FullName.Contains(search))
                                             .ToListAsync();
            return response;
        }

        public async Task EditAsync(int id, StudentEditDto request)
        {
            var student = await _context.Students.FindAsync(id);
            student.FullName = request.FullName;
            student.Email = request.Email;
            student.Adress = request.Adress;
            student.Age = request.Age;
            await _context.SaveChangesAsync();
        }
    }
}
