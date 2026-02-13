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
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Enroll([FromBody] EnrollmentDTO request)
            => Ok(await _enrollmentService.EnrollUserAsync(request.UserId, request.CourseId));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _enrollmentService.GetEnrollmentAsync(id));

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetUserEnrollments(string userId, [FromQuery] PaginatedRequest request)
            => Ok(await _enrollmentService.GetUserEnrollmentsAsync(userId, request));

        [HttpGet("course/{courseId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetCourseEnrollments(int courseId, [FromQuery] PaginatedRequest request)
            => Ok(await _enrollmentService.GetEnrollmentsByCourseAsync(courseId, request));

        [HttpPatch("{id}/progress")]
        [Authorize]
        public async Task<IActionResult> UpdateProgress(int id, [FromBody] UpdateProgressRequest request)
            => Ok(await _enrollmentService.UpdateProgressAsync(id, request.Progress));

        [HttpPatch("{id}/complete")]
        [Authorize]
        public async Task<IActionResult> Complete(int id)
            => Ok(await _enrollmentService.CompleteEnrollmentAsync(id));
    }
}