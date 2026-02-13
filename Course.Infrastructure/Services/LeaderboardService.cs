using Course.Domain.DTOs.Request;
using Course.Domain.DTOs.Response;
using Course.Domain.Identity;
using Course.Domain.Interfaces;
using Course.Domain.Models;
using Course.Infrastructure.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Course.Infrastructure.Services
{
    public class LeaderboardService : ILeaderboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;

        public LeaderboardService(IUnitOfWork unitOfWork, IUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }

        public async Task<PaginatedResponse<LeaderboardEntry>> GetCompanyLeaderboardAsync(int companyId, PaginatedRequest Request)
        {
            var userResponse = await _userService.GetUsersByCompanyAsync(companyId, Request);

            if (!userResponse.IsSuccess || userResponse.Data == null)
            {
                return PaginatedResponse<LeaderboardEntry>.Failure("Failed to load company users");
            }

            var users = userResponse.Data; // this is List<ApplicationUser>

            var leaderboardEntries = new List<LeaderboardEntry>();
            int baseRank = (Request.PageNumber - 1) * Request.PageSize + 1;
            int rank = baseRank;

            var sortedUsers = users
                .OrderByDescending(u => u.Points)
                .ToList(); // already paged from UserService

            foreach (var user in sortedUsers)
            {
                var badges = await _unitOfWork.EmployeeBadges.GetAsync(eb => eb.UserId == user.Id);
                var completedCourses = await _unitOfWork.Enrollments.GetAsync(
                    e => e.UserId == user.Id && e.Status == "Completed");

                leaderboardEntries.Add(new LeaderboardEntry
                {
                    UserId = user.Id,
                    UserName = user.FullName,
                    Points = user.Points,
                    Rank = rank++,
                    BadgesCount = badges.Count,
                    CompletedCourses = completedCourses.Count
                });
            }

            var paginated = new PaginatedResponse<LeaderboardEntry>
            {
                Data = leaderboardEntries,
                CurrentPage = userResponse.CurrentPage,
                PageSize = userResponse.PageSize,
                TotalCount = userResponse.TotalCount,
                TotalPages = userResponse.TotalPages,
                IsSuccess = true,
                Message = ""
            };

            return paginated;
        }

        public async Task<PaginatedResponse<LeaderboardEntry>> GetCourseLeaderboardAsync(int courseId, PaginatedRequest Request)
        {
            var enrollmentsResponse = await _unitOfWork.Enrollments.GetQueryable(e => e.CourseId == courseId)
                .ToPaginatedListAsync(Request.PageSize, Request.PageNumber, CancellationToken.None);

            if (!enrollmentsResponse.IsSuccess)
            {
                return PaginatedResponse<LeaderboardEntry>.Failure("Failed to load course enrollments");
            }

            var leaderboardEntries = new List<LeaderboardEntry>();
            int rank = (Request.PageNumber - 1) * Request.PageSize + 1;

            foreach (var enrollment in enrollmentsResponse.Data)
            {
                var userResponse = await _userService.GetUserByIdAsync(enrollment.UserId);
                if (userResponse.IsSuccess && userResponse.Data != null)
                {
                    var user = userResponse.Data;
                    var badges = await _unitOfWork.EmployeeBadges.GetAsync(eb => eb.UserId == user.Id);

                    leaderboardEntries.Add(new LeaderboardEntry
                    {
                        UserId = user.Id,
                        UserName = user.FullName,
                        Points = user.Points,
                        Rank = rank++,
                        BadgesCount = badges.Count,
                        CompletedCourses = 0  // or fetch if you want consistency
                    });
                }
            }

            var paginated = new PaginatedResponse<LeaderboardEntry>
            {
                Data = leaderboardEntries,
                CurrentPage = enrollmentsResponse.CurrentPage,
                PageSize = enrollmentsResponse.PageSize,
                TotalCount = enrollmentsResponse.TotalCount,
                TotalPages = enrollmentsResponse.TotalPages,
                IsSuccess = true,
                Message = ""
            };

            return paginated;
        }

        public async Task<BaseResponse<LeaderboardEntry>> GetUserRankAsync(string userId)
        {
            var userResponse = await _userService.GetUserByIdAsync(userId);
            if (!userResponse.IsSuccess || userResponse.Data == null)
                return await BaseResponse<LeaderboardEntry>.FailureAsync("User not found");

            var user = userResponse.Data;

            // For global/company rank we still need all users in the company
            // Warning: this can be expensive for large companies → consider caching or DB view later
            var companyUsersResponse = await _userService.GetUsersByCompanyAsync(user.CompanyId, new PaginatedRequest { PageNumber = 1, PageSize = 10000 });

            if (!companyUsersResponse.IsSuccess)
                return await BaseResponse<LeaderboardEntry>.FailureAsync("Failed to load company users");

            var sortedUsers = companyUsersResponse.Data
                .OrderByDescending(u => u.Points)
                .ToList();

            var rank = sortedUsers.FindIndex(u => u.Id == userId) + 1;

            var badges = await _unitOfWork.EmployeeBadges.GetAsync(eb => eb.UserId == userId);
            var completedCourses = await _unitOfWork.Enrollments.GetAsync(
                e => e.UserId == userId && e.Status == "Completed");

            var entry = new LeaderboardEntry
            {
                UserId = user.Id,
                UserName = user.FullName,
                Points = user.Points,
                Rank = rank,
                BadgesCount = badges.Count,
                CompletedCourses = completedCourses.Count
            };

            return await BaseResponse<LeaderboardEntry>.SuccessAsync(entry);
        }
    }
}