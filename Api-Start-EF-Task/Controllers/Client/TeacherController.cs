using Api_Start_EF_Task.Models;
using Api_Start_EF_Task.Services;
using Api_Start_EF_Task.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Start_EF_Task.Controllers.Client
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherService _teacherService;
        public TeacherController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var teachers = await _teacherService.GetAllAsync();
            return Ok(teachers);
        }
        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id)
        {
            try
            {
                var teacher = await _teacherService.GetByIdAsync(id);
                return Ok(teacher);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string search)
        {
            var teachers = await _teacherService.SearchAsync(search);
            return Ok(teachers);
        }
        [HttpGet]
        public async Task<IActionResult> Sort([FromQuery] string sort)
        {
            var teachers = await _teacherService.SortAsync(sort);
            return Ok(teachers);
        }
        [HttpGet]
        public async Task<IActionResult> Filter([FromQuery] string filter)
        {
            var teachers = await _teacherService.FilterAsync(filter);
            return Ok(teachers);
        }
    }
}
