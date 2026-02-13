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
    public class BadgeService : IBadgeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;
        // IMapper لو مش مستخدم فعليًا، ممكن تشيله – Mapster .Adapt شغال كويس بدون IMapper في معظم الحالات

        public BadgeService(IUnitOfWork unitOfWork, IUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }

        public async Task<BaseResponse<int>> CreateBadgeAsync(BadgeDTO badgeDTO)
        {
            var badge = badgeDTO.Adapt<Badge>();
            await _unitOfWork.Badges.CreateAsync(badge);
            await _unitOfWork.CompleteAsync();
            return await BaseResponse<int>.SuccessAsync(badge.BadgeId);
        }

        public async Task<BaseResponse<Badge>> GetBadgeByIdAsync(int id)
        {
            var badge = await _unitOfWork.Badges.GetOneAsync(b => b.BadgeId == id);
            if (badge == null)
                return await BaseResponse<Badge>.FailureAsync("Badge Not Found");

            return await BaseResponse<Badge>.SuccessAsync(badge);
        }

        public async Task<PaginatedResponse<Badge>> GetAllBadgesAsync(PaginatedRequest Request)
        {
            var query = _unitOfWork.Badges.GetQueryable();

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<string>> AwardBadgeToUserAsync(string userId, int badgeId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                return await BaseResponse<string>.FailureAsync("User Not Found");

            var badge = await _unitOfWork.Badges.GetOneAsync(b => b.BadgeId == badgeId);
            if (badge == null)
                return await BaseResponse<string>.FailureAsync("Badge Not Found");

            var existingBadge = await _unitOfWork.EmployeeBadges.GetOneAsync(
                eb => eb.UserId == userId && eb.BadgeId == badgeId);

            if (existingBadge != null)
                return await BaseResponse<string>.FailureAsync("User already has this badge");

            var employeeBadge = new EmployeeBadge
            {
                UserId = userId,
                BadgeId = badgeId,
                AwardedAt = DateTime.UtcNow
            };

            await _unitOfWork.EmployeeBadges.CreateAsync(employeeBadge);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Badge awarded successfully");
        }

        public async Task<PaginatedResponse<Badge>> GetUserBadgesAsync(string userId, PaginatedRequest Request)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                throw new ArgumentException("User not found");

            
            var employeeBadges=_unitOfWork.EmployeeBadges.GetQueryable(eb=>eb.UserId == userId);
            var query = _unitOfWork.Badges.GetQueryable()
                .Where(b => employeeBadges.Any(eb => eb.UserId == userId && eb.BadgeId == b.BadgeId));

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<string>> UpdateBadgeAsync(BadgeDTO badgeDTO)
        {
            if (badgeDTO.BadgeId <= 0)
                return await BaseResponse<string>.FailureAsync("Invalid badge ID");

            var existingBadge = await _unitOfWork.Badges.GetOneAsync(b => b.BadgeId == badgeDTO.BadgeId);
            if (existingBadge == null)
                return await BaseResponse<string>.FailureAsync("Badge Not Found");

            badgeDTO.Adapt(existingBadge);
            _unitOfWork.Badges.Update(existingBadge);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Badge Updated Successfully");
        }

        public async Task<BaseResponse<string>> DeleteBadgeAsync(int id)
        {
            var badge = await _unitOfWork.Badges.GetOneAsync(b => b.BadgeId == id);
            if (badge == null)
                return await BaseResponse<string>.FailureAsync("Badge Not Found");

            _unitOfWork.Badges.Delete(badge);
            await _unitOfWork.CompleteAsync();

            return await BaseResponse<string>.SuccessAsync("Badge Deleted Successfully");
        }
    }
}