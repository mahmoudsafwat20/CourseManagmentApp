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
    public interface IBadgeService
    {
        Task<BaseResponse<int>> CreateBadgeAsync(BadgeDTO badgeDTO);

        Task<BaseResponse<Badge>> GetBadgeByIdAsync(int id);

        Task<PaginatedResponse<Badge>> GetAllBadgesAsync(PaginatedRequest Request);

        Task<BaseResponse<string>> AwardBadgeToUserAsync(string userId, int badgeId);

        Task<PaginatedResponse<Badge>> GetUserBadgesAsync(string userId, PaginatedRequest Request);

        Task<BaseResponse<string>> UpdateBadgeAsync(BadgeDTO badgeDTO);

        Task<BaseResponse<string>> DeleteBadgeAsync(int id);
    }
}
