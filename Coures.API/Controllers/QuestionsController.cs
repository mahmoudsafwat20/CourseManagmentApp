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
    public class QuestionsController : ControllerBase
    {
        private readonly IQuestionService _questionService;

        public QuestionsController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] QuestionDTO dto)
            => Ok(await _questionService.CreateQuestionAsync(dto));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _questionService.GetQuestionByIdAsync(id));

        [HttpGet("quiz/{quizId}")]
        [Authorize]
        public async Task<IActionResult> GetByQuiz(int quizId, [FromQuery] PaginatedRequest request)
            => Ok(await _questionService.GetQuestionsByQuizAsync(quizId, request));

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] QuestionDTO dto)
            => Ok(await _questionService.UpdateQuestionAsync(dto));

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
            => Ok(await _questionService.DeleteQuestionAsync(id));
    }
}