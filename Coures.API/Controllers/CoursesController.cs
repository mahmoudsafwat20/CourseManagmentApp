using Course.Domain.DTOs.Request;
using Course.Domain.Interfaces;
using CourseManagment.CORE.DTOs.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Coures.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] courseRequest request)
            => Ok(await _courseService.CreateCourseAsync(request));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _courseService.GetCourseByIdAsync(id));

        [HttpGet("company/{companyId}")]
        [Authorize]
        public async Task<IActionResult> GetByCompany(int companyId, [FromQuery] PaginatedRequest request)
            => Ok(await _courseService.GetCoursesByCompanyAsync(companyId, request));

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] courseRequest request)
            => Ok(await _courseService.UpdateCourseAsync(id,request));

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _courseService.DeleteCourseAsync(id));
    }
}