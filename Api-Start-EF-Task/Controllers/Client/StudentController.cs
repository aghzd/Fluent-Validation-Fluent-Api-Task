using Api_Start_EF_Task.Data;
using Api_Start_EF_Task.DTOs.Student;
using Api_Start_EF_Task.Models;
using Api_Start_EF_Task.Services;
using Api_Start_EF_Task.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_Start_EF_Task.Controllers.Client
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _studentService.GetAllAsync();
            if (response == null) return NotFound();
            return Ok(response);
        }
       
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string search)
        {
            var response = await _studentService.SearchAsync(search);
            if (response == null) return NotFound();
            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
           var response = await _studentService.GetByIdAsync(id);
            if (response == null) return NotFound();
            return Ok(response);
        }
        [HttpGet]
        public async Task<IActionResult> Sort([FromQuery] string sort)
        {
            var teachers = await _studentService.SortAsync(sort);
            return Ok(teachers);
        }
    }
}
