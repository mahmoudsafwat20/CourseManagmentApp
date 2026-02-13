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
    public class LessonService : ILessonService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LessonService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponse<int>> CreateLessonAsync(LessonRequest lessonRequest)
        {
            var lesson = lessonRequest.Adapt<Lesson>();

            await _unitOfWork.Lessons.CreateAsync(lesson);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<int>.SuccessAsync(lesson.LessonId);
        }

        public async Task<BaseResponse<Lesson>> GetLessonByIdAsync(int id)
        {
            var lesson = await _unitOfWork.Lessons.GetOneAsync(l => l.LessonId == id);
            if (lesson == null)
                return await BaseResponse<Lesson>.FailureAsync("Lesson Not Found");

            return await BaseResponse<Lesson>.SuccessAsync(lesson);
        }

        public async Task<PaginatedResponse<Lesson>> GetLessonsByCourseIdAsync(int courseId, PaginatedRequest Request)
        {
            var query = _unitOfWork.Lessons.GetQueryable(l => l.CourseId == courseId);

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<string>> UpdateLessonAsync(LessonRequest lessonRequest)
        {
            if (lessonRequest.LessonId <= 0)
                return await BaseResponse<string>.FailureAsync("Invalid Lesson ID");

            var existingLesson = await _unitOfWork.Lessons.GetOneAsync(l => l.LessonId == lessonRequest.LessonId);
            if (existingLesson == null)
                return await BaseResponse<string>.FailureAsync("Lesson Not Found");

            lessonRequest.Adapt(existingLesson);
            _unitOfWork.Lessons.Update(existingLesson);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Lesson Updated Successfully");
        }

        public async Task<BaseResponse<string>> DeleteLessonAsync(int id)
        {
            var lesson = await _unitOfWork.Lessons.GetOneAsync(l => l.LessonId == id);
            if (lesson == null)
                return await BaseResponse<string>.FailureAsync("Lesson Not Found");

            _unitOfWork.Lessons.Delete(lesson);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Lesson Deleted Successfully");
        }
    }
}