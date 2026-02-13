using Course.Domain.DTOs.Request;
using Course.Domain.DTOs.Response;
using Course.Domain.Interfaces;
using Course.Domain.Models;
using Course.Infrastructure.Extensions;
using CourseManagment.CORE.DTOs.Request;
using Mapster;
using System;
using System.Threading.Tasks;

namespace Course.Infrastructure.Services
{
    public class QuizService : IQuizService
    {
        private readonly IUnitOfWork _unitOfWork;

        public QuizService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponse<int>> CreateQuizAsync(QuizDTO quizDTO)
        {
            var quiz = quizDTO.Adapt<Quiz>();

            await _unitOfWork.Quizzes.CreateAsync(quiz);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<int>.SuccessAsync(quiz.QuizId);
        }

        public async Task<BaseResponse<Quiz>> GetQuizByIdAsync(int id)
        {
            var quiz = await _unitOfWork.Quizzes.GetOneAsync(q => q.QuizId == id);
            if (quiz == null)
                return await BaseResponse<Quiz>.FailureAsync("Quiz Not Found");

            return await BaseResponse<Quiz>.SuccessAsync(quiz);
        }

        public async Task<PaginatedResponse<Quiz>> GetQuizzesByCourseAsync(int courseId, PaginatedRequest Request)
        {
            var query = _unitOfWork.Quizzes.GetQueryable(q => q.CourseId == courseId);

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<string>> UpdateQuizAsync(QuizDTO quizDTO)
        {
            if (quizDTO.QuizId <= 0)
                return await BaseResponse<string>.FailureAsync("Invalid Quiz ID");

            var existingQuiz = await _unitOfWork.Quizzes.GetOneAsync(q => q.QuizId == quizDTO.QuizId);
            if (existingQuiz == null)
                return await BaseResponse<string>.FailureAsync("Quiz Not Found");

            quizDTO.Adapt(existingQuiz);
            _unitOfWork.Quizzes.Update(existingQuiz);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Quiz Updated Successfully");
        }

        public async Task<BaseResponse<string>> DeleteQuizAsync(int id)
        {
            var quiz = await _unitOfWork.Quizzes.GetOneAsync(q => q.QuizId == id);
            if (quiz == null)
                return await BaseResponse<string>.FailureAsync("Quiz Not Found");

            _unitOfWork.Quizzes.Delete(quiz);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Quiz Deleted Successfully");
        }
    }
}