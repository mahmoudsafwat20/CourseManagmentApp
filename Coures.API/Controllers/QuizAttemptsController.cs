using Course.Domain.DTOs.Request;
using Course.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Coures.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizAttemptsController : ControllerBase
    {
        private readonly IQuizAttemptService _quizAttemptService;

        public QuizAttemptsController(IQuizAttemptService quizAttemptService)
        {
            _quizAttemptService = quizAttemptService;
        }

        [HttpPost("start")]
        [Authorize]
        public async Task<IActionResult> Start([FromBody] StartQuizAttemptRequest request)
            => Ok(await _quizAttemptService.StartQuizAttemptAsync(request.UserId, request.QuizId));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _quizAttemptService.GetQuizAttemptByIdAsync(id));

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetUserAttempts(string userId, [FromQuery] PaginatedRequest request)
            => Ok(await _quizAttemptService.GetUserQuizAttemptsAsync(userId, request));

        [HttpPost("{id}/submit")]
        [Authorize]
        public async Task<IActionResult> Submit(int id, [FromBody] SubmitQuizAttemptRequest request)
            => Ok(await _quizAttemptService.SubmitQuizAttemptAsync(id, request.Answers));
    }
}