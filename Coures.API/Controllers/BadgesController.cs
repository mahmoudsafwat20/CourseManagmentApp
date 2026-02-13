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
    public class BadgesController : ControllerBase
    {
        private readonly IBadgeService _badgeService;

        public BadgesController(IBadgeService badgeService)
        {
            _badgeService = badgeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginatedRequest request)
            => Ok(await _badgeService.GetAllBadgesAsync(request));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _badgeService.GetBadgeByIdAsync(id));

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] BadgeDTO dto)
            => Ok(await _badgeService.CreateBadgeAsync(dto));

        [HttpPost("award")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Award([FromBody] AwardBadgeRequest request)
            => Ok(await _badgeService.AwardBadgeToUserAsync(request.UserId, request.BadgeId));

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetUserBadges(string userId, [FromQuery] PaginatedRequest request)
            => Ok(await _badgeService.GetUserBadgesAsync(userId, request));

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] BadgeDTO dto)
            => Ok(await _badgeService.UpdateBadgeAsync(dto));

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _badgeService.DeleteBadgeAsync(id));
    }
}