using Course.Domain.DTOs.Request;
using Course.Domain.DTOs.Response;
using CourseManagment.CORE.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Domain.Interfaces
{
    public interface ICourseService
    {
        Task<BaseResponse<int>> CreateCourseAsync(courseRequest courseRequest);

        Task<BaseResponse<Course.Domain.Models.Course>> GetCourseByIdAsync(int id);

        Task<PaginatedResponse<Course.Domain.Models.Course>> GetCoursesByCompanyAsync(int companyId, PaginatedRequest Request);

        Task<BaseResponse<string>> UpdateCourseAsync(int id, courseRequest courseRequest);

        Task<BaseResponse<string>> DeleteCourseAsync(int id);
    }
}
