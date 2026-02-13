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
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CourseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponse<int>> CreateCourseAsync(courseRequest courseRequest)
        {
            var course = courseRequest.Adapt<Course.Domain.Models.Course>();
            course.CreatedAt = DateTime.UtcNow;

            await _unitOfWork.Courses.CreateAsync(course);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<int>.SuccessAsync(course.CourseId);
        }

        public async Task<BaseResponse<Course.Domain.Models.Course>> GetCourseByIdAsync(int id)
        {
            var course = await _unitOfWork.Courses.GetOneAsync(c => c.CourseId == id);
            if (course == null)
                return await BaseResponse<Course.Domain.Models.Course>.FailureAsync("Course Not Found");

            return await BaseResponse<Course.Domain.Models.Course>.SuccessAsync(course);
        }

        public async Task<PaginatedResponse<Course.Domain.Models.Course>> GetCoursesByCompanyAsync(int companyId, PaginatedRequest Request)
        {
           
            var query = _unitOfWork.Courses.GetQueryable(c => c.CompanyId == companyId);

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<string>> UpdateCourseAsync(int id, courseRequest courseRequest)
        {
            var course = await _unitOfWork.Courses.GetOneAsync(c => c.CourseId == id);
            if (course == null)
                return await BaseResponse<string>.FailureAsync("Course Not Found");

            courseRequest.Adapt(course); 

            _unitOfWork.Courses.Update(course);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Course Updated Successfully");
        }

        public async Task<BaseResponse<string>> DeleteCourseAsync(int id)
        {
            var course = await _unitOfWork.Courses.GetOneAsync(c => c.CourseId == id);
            if (course == null)
                return await BaseResponse<string>.FailureAsync("Course Not Found");

            _unitOfWork.Courses.Delete(course);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Course Deleted Successfully");
        }
    }
}