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
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _quizService;

        public QuizzesController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] QuizDTO dto)
            => Ok(await _quizService.CreateQuizAsync(dto));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _quizService.GetQuizByIdAsync(id));

        [HttpGet("course/{courseId}")]
        [Authorize]
        public async Task<IActionResult> GetByCourse(int courseId, [FromQuery] PaginatedRequest request)
            => Ok(await _quizService.GetQuizzesByCourseAsync(courseId, request));

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] QuizDTO dto)
            => Ok(await _quizService.UpdateQuizAsync(dto));

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _quizService.DeleteQuizAsync(id));
    }
}