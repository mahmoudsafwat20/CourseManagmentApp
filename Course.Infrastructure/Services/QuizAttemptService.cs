using Course.Domain.DTOs.Request;
using Course.Domain.DTOs.Response;
using Course.Domain.Interfaces;
using Course.Domain.Models;
using Course.Infrastructure.Extensions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Course.Infrastructure.Services
{
    public class QuizAttemptService : IQuizAttemptService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;

        public QuizAttemptService(IUnitOfWork unitOfWork, IUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }

        public async Task<BaseResponse<int>> StartQuizAttemptAsync(string userId, int quizId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                return await BaseResponse<int>.FailureAsync("User not found");

            var attempt = new QuizAttempt
            {
                UserId = userId,
                QuizId = quizId,
                AttemptDate = DateTime.UtcNow,
                Passed = false
            };

            await _unitOfWork.QuizAttempts.CreateAsync(attempt);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<int>.SuccessAsync(attempt.QuizAttemptId);
        }

        public async Task<BaseResponse<QuizAttempt>> GetQuizAttemptByIdAsync(int attemptId)
        {
            var attempt = await _unitOfWork.QuizAttempts.GetOneAsync(q => q.QuizAttemptId == attemptId);
            if (attempt == null)
                return await BaseResponse<QuizAttempt>.FailureAsync("Quiz attempt not found");

            return await BaseResponse<QuizAttempt>.SuccessAsync(attempt);
        }

        public async Task<PaginatedResponse<QuizAttempt>> GetUserQuizAttemptsAsync(string userId, PaginatedRequest Request)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            var query = _unitOfWork.QuizAttempts.GetQueryable(q => q.UserId == userId);

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<QuizAttempt>> SubmitQuizAttemptAsync(int attemptId, Dictionary<int, string> answers)
        {
            var attempt = await _unitOfWork.QuizAttempts.GetOneAsync(q => q.QuizAttemptId == attemptId);
            if (attempt == null)
                return await BaseResponse<QuizAttempt>.FailureAsync("Quiz attempt not found");

            var questions = await _unitOfWork.Questions.GetAsync(q => q.QuizId == attempt.QuizId);
            var quiz = await _unitOfWork.Quizzes.GetOneAsync(q => q.QuizId == attempt.QuizId);

            if (questions == null || !questions.Any())
                return await BaseResponse<QuizAttempt>.FailureAsync("No questions found for this quiz");

            int correctAnswers = 0;
            foreach (var question in questions)
            {
                if (answers.TryGetValue(question.QuestionId, out var selectedAnswer) &&
                    selectedAnswer == question.CorrectAnswer)
                {
                    correctAnswers++;
                }
            }

            attempt.Score = (int)((correctAnswers / (double)questions.Count) * 100);
            attempt.Passed = quiz?.PassingScore == null || attempt.Score >= quiz.PassingScore;

            _unitOfWork.QuizAttempts.Update(attempt);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<QuizAttempt>.SuccessAsync(attempt);
        }
    }
}