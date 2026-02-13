using Course.Domain.DTOs.Request;
using Course.Domain.DTOs.Response;
using Course.Domain.Interfaces;
using Course.Domain.Models;
using Course.Infrastructure.Extensions;
using System;
using System.Threading.Tasks;

namespace Course.Infrastructure.Services
{
    public class PointsService : IPointsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;

        public PointsService(IUnitOfWork unitOfWork, IUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }

        public async Task<BaseResponse<string>> AwardPointsAsync(string userId, int points, string reason)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                return await BaseResponse<string>.FailureAsync("User not found");

            var transaction = new PointTransaction
            {
                UserId = userId,
                Points = points,
                Reason = reason,
                TransactionDate = DateTime.UtcNow
            };

            await _unitOfWork.PointTransactions.CreateAsync(transaction);

            user.Data.Points += points;
            await  _userService.UpdateUserAsync(user.Data);

            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Points awarded successfully");
        }

        public async Task<PaginatedResponse<PointTransaction>> GetUserPointsAsync(string userId, PaginatedRequest Request)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            var query = _unitOfWork.PointTransactions.GetQueryable(p => p.UserId == userId);

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<int>> GetUserTotalPointsAsync(string userId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                return await BaseResponse<int>.FailureAsync(0, "User not found");

            return await BaseResponse<int>.SuccessAsync(user.Data.Points);
        }
    }
}