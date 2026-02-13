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
    public interface IEnrollmentService
    {
        Task<BaseResponse<int>> EnrollUserAsync(string userId, int courseId);

        Task<BaseResponse<Enrollment>> GetEnrollmentAsync(int enrollmentId);

        Task<PaginatedResponse<Enrollment>> GetUserEnrollmentsAsync(string userId, PaginatedRequest Request);

        Task<PaginatedResponse<Enrollment>> GetEnrollmentsByCourseAsync(int courseId, PaginatedRequest Request);

        Task<BaseResponse<string>> UpdateProgressAsync(int enrollmentId, decimal progress);

        Task<BaseResponse<string>> CompleteEnrollmentAsync(int enrollmentId);

        Task<BaseResponse<string>> DeleteEnrollmentAsync(int id);

        Task<BaseResponse<string>> UpdateEnrollmentAsync(EnrollmentDTO enrollmentDTO);
    }
}
