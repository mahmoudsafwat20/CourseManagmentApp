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
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;
        private readonly IPointsService _pointsService;

        public EnrollmentService(IUnitOfWork unitOfWork, IUserService userService, IPointsService pointsService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
            _pointsService = pointsService;
        }

        public async Task<BaseResponse<int>> EnrollUserAsync(string userId, int courseId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                return await BaseResponse<int>.FailureAsync("User not found");

            var existingEnrollment = await _unitOfWork.Enrollments.GetOneAsync(
                e => e.UserId == userId && e.CourseId == courseId);

            if (existingEnrollment != null)
                return await BaseResponse<int>.FailureAsync("User is already enrolled in this course");

            var enrollment = new Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                Progress = 0,
                Status = "Active",
                EnrolledAt = DateTime.UtcNow
            };

            await _unitOfWork.Enrollments.CreateAsync(enrollment);
            await _unitOfWork.CompleteAsync();

            await _pointsService.AwardPointsAsync(userId, 10, "Course enrollment");

            return await BaseResponse<int>.SuccessAsync(enrollment.EnrollmentId);
        }

        public async Task<BaseResponse<Enrollment>> GetEnrollmentAsync(int enrollmentId)
        {
            var enrollment = await _unitOfWork.Enrollments.GetOneAsync(e => e.EnrollmentId == enrollmentId);
            if (enrollment == null)
                return await BaseResponse<Enrollment>.FailureAsync("Enrollment Not Found");

            return await BaseResponse<Enrollment>.SuccessAsync(enrollment);
        }

        public async Task<PaginatedResponse<Enrollment>> GetUserEnrollmentsAsync(string userId, PaginatedRequest Request)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            var query = _unitOfWork.Enrollments.GetQueryable(e => e.UserId == userId);

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<PaginatedResponse<Enrollment>> GetEnrollmentsByCourseAsync(int courseId, PaginatedRequest Request)
        {
            var query = _unitOfWork.Enrollments.GetQueryable(e => e.CourseId == courseId);

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<string>> UpdateProgressAsync(int enrollmentId, decimal progress)
        {
            var enrollment = await _unitOfWork.Enrollments.GetOneAsync(e => e.EnrollmentId == enrollmentId);
            if (enrollment == null)
                return await BaseResponse<string>.FailureAsync("Enrollment Not Found");

            enrollment.Progress = Math.Min(progress, 100);

            if (progress >= 100)
            {
                enrollment.Status = "Completed";
                await _pointsService.AwardPointsAsync(enrollment.UserId, 100, "Course completion");
            }

            _unitOfWork.Enrollments.Update(enrollment);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Progress updated successfully");
        }

        public async Task<BaseResponse<string>> CompleteEnrollmentAsync(int enrollmentId)
        {
            return await UpdateProgressAsync(enrollmentId, 100);
        }

        public async Task<BaseResponse<string>> DeleteEnrollmentAsync(int id)
        {
            var enrollment = await _unitOfWork.Enrollments.GetOneAsync(e => e.EnrollmentId == id);
            if (enrollment == null)
                return await BaseResponse<string>.FailureAsync("Enrollment Not Found");

            _unitOfWork.Enrollments.Delete(enrollment);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Enrollment Deleted Successfully");
        }

        public async Task<BaseResponse<string>> UpdateEnrollmentAsync(EnrollmentDTO enrollmentDTO)
        {
            var enrollment = await _unitOfWork.Enrollments.GetOneAsync(e => e.EnrollmentId == enrollmentDTO.EnrollmentId);
            if (enrollment == null)
                return await BaseResponse<string>.FailureAsync("Enrollment Not Found");

            enrollmentDTO.Adapt(enrollment);
            _unitOfWork.Enrollments.Update(enrollment);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Enrollment Updated Successfully");
        }
    }
}