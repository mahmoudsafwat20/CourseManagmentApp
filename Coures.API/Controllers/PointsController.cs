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
    public class PointsController : ControllerBase
    {
        private readonly IPointsService _pointsService;

        public PointsController(IPointsService pointsService)
        {
            _pointsService = pointsService;
        }

        [HttpPost("award")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Award([FromBody] AwardPointsRequest request)
            => Ok(await _pointsService.AwardPointsAsync(request.UserId, request.Points, request.Reason));

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetUserPoints(string userId, [FromQuery] PaginatedRequest request)
            => Ok(await _pointsService.GetUserPointsAsync(userId, request));

        [HttpGet("user/{userId}/total")]
        [Authorize]
        public async Task<IActionResult> GetTotalPoints(string userId)
            => Ok(await _pointsService.GetUserTotalPointsAsync(userId));
    }
}