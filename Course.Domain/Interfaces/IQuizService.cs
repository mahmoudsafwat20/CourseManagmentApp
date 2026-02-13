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
    public interface IQuizService
    {
        Task<BaseResponse<int>> CreateQuizAsync(QuizDTO quizDTO);

        Task<BaseResponse<Quiz>> GetQuizByIdAsync(int id);

        Task<PaginatedResponse<Quiz>> GetQuizzesByCourseAsync(int courseId, PaginatedRequest Request);

        Task<BaseResponse<string>> UpdateQuizAsync(QuizDTO quizDTO);

        Task<BaseResponse<string>> DeleteQuizAsync(int id);
    }
}
