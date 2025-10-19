using Api_Start_EF_Task.DTOs.Education;
using Api_Start_EF_Task.DTOs.Teacher;
using Api_Start_EF_Task.Helpers.Exceptions;
using Api_Start_EF_Task.Services;
using Api_Start_EF_Task.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Start_EF_Task.Controllers.Admin
{
    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherService _teacherService;
        public TeacherController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TeacherCreateDto request)
        {
            try
            {
                await _teacherService.CreateAsync(request);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            return CreatedAtAction(nameof(Create), "Success Created");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                await _teacherService.DeleteAsync(id);
                return Ok();
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit([FromRoute] int id, [FromBody] TeacherEditDto request)
        {
            try
            {
                await _teacherService.EditAsync(id, request);
                return Ok();
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
