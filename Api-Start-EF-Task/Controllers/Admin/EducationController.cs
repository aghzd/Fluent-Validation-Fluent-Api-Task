using Api_Start_EF_Task.DTOs.Education;
using Api_Start_EF_Task.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Start_EF_Task.Controllers.Admin
{
    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class EducationController : ControllerBase
    {
        private readonly IEducationService _educationService;
        public EducationController(IEducationService educationService)
        {
            _educationService = educationService;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EducationCreateDto model)
        {
            await _educationService.CreateAsync(model);
            return CreatedAtAction(nameof(Create), "Success Created");
        }
    }
}