using Course.Domain.DTOs.Request;
using Course.Domain.DTOs.Response;
using Course.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Domain.Interfaces
{
    public interface IQuizAttemptService
    {
        Task<BaseResponse<int>> StartQuizAttemptAsync(string userId, int quizId);

        Task<BaseResponse<QuizAttempt>> GetQuizAttemptByIdAsync(int attemptId);

        Task<PaginatedResponse<QuizAttempt>> GetUserQuizAttemptsAsync(string userId, PaginatedRequest Request);

        Task<BaseResponse<QuizAttempt>> SubmitQuizAttemptAsync(int attemptId, Dictionary<int, string> answers);
    }
}
