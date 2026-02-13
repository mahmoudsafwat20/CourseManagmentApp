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
    public interface IPointsService
    {
        Task<BaseResponse<string>> AwardPointsAsync(string userId, int points, string reason);

        Task<PaginatedResponse<PointTransaction>> GetUserPointsAsync(string userId, PaginatedRequest Request);

        Task<BaseResponse<int>> GetUserTotalPointsAsync(string userId);
    }
}
