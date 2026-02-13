using Course.Domain.DTOs.Request;
using Course.Domain.DTOs.Response;
using Course.Domain.Models;
using CourseManagment.CORE.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Domain.Interfaces
{
    public interface IQuestionService
    {
        Task<BaseResponse<int>> CreateQuestionAsync(QuestionDTO questionDTO);

        Task<BaseResponse<Question>> GetQuestionByIdAsync(int id);

        Task<PaginatedResponse<Question>> GetQuestionsByQuizAsync(int quizId, PaginatedRequest Request);

        Task<BaseResponse<string>> UpdateQuestionAsync(QuestionDTO questionDTO);

        Task<BaseResponse<string>> DeleteQuestionAsync(int id);
    }
}
