using Course.Domain.DTOs.Request;
using Course.Domain.DTOs.Response;
using Course.Domain.Identity;
using CourseManagment.CORE.DTOs.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Domain.Interfaces
{
    public interface IUserService
    {
        Task<BaseResponse<string>> CreateUserAsync(CreateUserRequest userRequest, string password);

        Task<BaseResponse<ApplicationUser>> GetUserByIdAsync(string id);

        Task<BaseResponse<ApplicationUser>> GetUserByEmailAsync(string email);

        Task<PaginatedResponse<ApplicationUser>> GetAllUsersAsync(PaginatedRequest Request);

        Task<PaginatedResponse<ApplicationUser>> GetUsersByCompanyAsync(int companyId, PaginatedRequest Request);

        Task<BaseResponse<string>> UpdateUserAsync(ApplicationUser user);

        Task<BaseResponse<string>> DeleteUserAsync(string id);

        Task<BaseResponse<bool>> CheckPasswordAsync(ApplicationUser user, string password);

        Task<BaseResponse<string>> UpdatePasswordAsync(string userId, string currentPassword, string newPassword);

        Task<BaseResponse<UserStatistics>> GetUserStatisticsAsync(string userId);

        Task<BaseResponse<int>> GetUserTotalPointsAsync(string userId);

        Task<BaseResponse<int>> GetUserCompletedCoursesAsync(string userId);

        Task<BaseResponse<int>> GetUserBadgesCountAsync(string userId);

        // Bulk operations - kept as List return for simplicity
        Task<List<ApplicationUser>> BulkCreateUsersAsync(List<ApplicationUser> users, string defaultPassword);

        Task<string> GenerateBulkImportTemplateAsync();
    }

    public class UserStatistics
    {
        public string UserId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public int TotalPoints { get; set; }
        public int CompletedCourses { get; set; }
        public int ActiveEnrollments { get; set; }
        public int BadgesCount { get; set; }
        public int QuizAttempts { get; set; }
        public int PassedQuizzes { get; set; }
        public decimal AverageQuizScore { get; set; }
        public DateTime? LastActivity { get; set; }
    }
}
