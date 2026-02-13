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
    public class QuestionService : IQuestionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public QuestionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponse<int>> CreateQuestionAsync(QuestionDTO questionDTO)
        {
            var question = questionDTO.Adapt<Question>();

            await _unitOfWork.Questions.CreateAsync(question);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<int>.SuccessAsync(question.QuestionId);
        }

        public async Task<BaseResponse<Question>> GetQuestionByIdAsync(int id)
        {
            var question = await _unitOfWork.Questions.GetOneAsync(q => q.QuestionId == id);
            if (question == null)
                return await BaseResponse<Question>.FailureAsync("Question Not Found");

            return await BaseResponse<Question>.SuccessAsync(question);
        }

        public async Task<PaginatedResponse<Question>> GetQuestionsByQuizAsync(int quizId, PaginatedRequest Request)
        {
            var query = _unitOfWork.Questions.GetQueryable(q => q.QuizId == quizId);

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<string>> UpdateQuestionAsync(QuestionDTO questionDTO)
        {
            if (questionDTO.QuestionId <= 0)
                return await BaseResponse<string>.FailureAsync("Invalid Question ID");

            var existingQuestion = await _unitOfWork.Questions.GetOneAsync(q => q.QuestionId == questionDTO.QuestionId);
            if (existingQuestion == null)
                return await BaseResponse<string>.FailureAsync("Question Not Found");

            questionDTO.Adapt(existingQuestion);
            _unitOfWork.Questions.Update(existingQuestion);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Question Updated Successfully");
        }

        public async Task<BaseResponse<string>> DeleteQuestionAsync(int id)
        {
            var question = await _unitOfWork.Questions.GetOneAsync(q => q.QuestionId == id);
            if (question == null)
                return await BaseResponse<string>.FailureAsync("Question Not Found");

            _unitOfWork.Questions.Delete(question);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Question Deleted Successfully");
        }
    }
}