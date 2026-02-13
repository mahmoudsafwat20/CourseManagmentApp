using Course.Domain.DTOs.Request;
using Course.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Coures.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaderboardController : ControllerBase
    {
        private readonly ILeaderboardService _leaderboardService;

        public LeaderboardController(ILeaderboardService leaderboardService)
        {
            _leaderboardService = leaderboardService;
        }

        [HttpGet("company/{companyId}")]
        [Authorize]
        public async Task<IActionResult> GetCompanyLeaderboard(int companyId, [FromQuery] PaginatedRequest request)
            => Ok(await _leaderboardService.GetCompanyLeaderboardAsync(companyId, request));

        [HttpGet("course/{courseId}")]
        [Authorize]
        public async Task<IActionResult> GetCourseLeaderboard(int courseId, [FromQuery] PaginatedRequest request)
            => Ok(await _leaderboardService.GetCourseLeaderboardAsync(courseId, request));

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetUserRank(string userId)
            => Ok(await _leaderboardService.GetUserRankAsync(userId));
    }
}