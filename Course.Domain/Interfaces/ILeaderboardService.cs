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
    public interface ILeaderboardService
    {
        Task<PaginatedResponse<LeaderboardEntry>> GetCompanyLeaderboardAsync(int companyId, PaginatedRequest Request);

        Task<PaginatedResponse<LeaderboardEntry>> GetCourseLeaderboardAsync(int courseId, PaginatedRequest Request);

        Task<BaseResponse<LeaderboardEntry>> GetUserRankAsync(string userId);
    }
}
