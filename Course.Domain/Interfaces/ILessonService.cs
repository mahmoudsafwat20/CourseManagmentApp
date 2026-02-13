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
    public interface ILessonService
    {
        Task<BaseResponse<int>> CreateLessonAsync(LessonRequest lessonRequest);

        Task<BaseResponse<Lesson>> GetLessonByIdAsync(int id);

        Task<PaginatedResponse<Lesson>> GetLessonsByCourseIdAsync(int courseId, PaginatedRequest Request);

        Task<BaseResponse<string>> UpdateLessonAsync(LessonRequest lessonRequest);

        Task<BaseResponse<string>> DeleteLessonAsync(int id);

    }
}
