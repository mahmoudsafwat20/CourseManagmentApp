using Course.Domain.DTOs.Request;
using Course.Domain.DTOs.Response;
using Course.Domain.Identity;
using Course.Domain.Interfaces;
using Course.Domain.Models;
using Course.Infrastructure.Extensions;
using CourseManagment.CORE.DTOs.Request;
using Mapster;
using Microsoft.AspNetCore.Identity;
using System.Text;

namespace Course.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<BaseResponse<string>> CreateUserAsync(CreateUserRequest userRequest, string password)
        {
            var user = userRequest.Adapt<ApplicationUser>();

            var company = await _unitOfWork.Companies.GetOneAsync(c => c.CompanyId == user.CompanyId);
            if (company == null)
                return await BaseResponse<string>.FailureAsync("Company does not exist");

            user.CreatedAt = DateTime.UtcNow;
            user.IsActive = true;
            user.EmailConfirmed = true;

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return await BaseResponse<string>.FailureAsync($"Failed to create user: {errors}");
            }

            await _userManager.AddToRoleAsync(user, "Employee");

            return await BaseResponse<string>.SuccessAsync(user.Id, "User created successfully");
        }

        public async Task<BaseResponse<ApplicationUser>> GetUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return await BaseResponse<ApplicationUser>.FailureAsync("User not found");

            return await BaseResponse<ApplicationUser>.SuccessAsync(user);
        }

        public async Task<BaseResponse<ApplicationUser>> GetUserByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return await BaseResponse<ApplicationUser>.FailureAsync("User not found");

            return await BaseResponse<ApplicationUser>.SuccessAsync(user);
        }

        public async Task<PaginatedResponse<ApplicationUser>> GetAllUsersAsync(PaginatedRequest Request)
        {
            var query = _userManager.Users.AsQueryable();

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<PaginatedResponse<ApplicationUser>> GetUsersByCompanyAsync(int companyId, PaginatedRequest Request)
        {
            var query = _userManager.Users
                .Where(u => u.CompanyId == companyId);

            return await query.ToPaginatedListAsync(
                Request.PageSize,
                Request.PageNumber,
                CancellationToken.None
            );
        }

        public async Task<BaseResponse<string>> UpdateUserAsync(ApplicationUser user)
        {
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return await BaseResponse<string>.FailureAsync($"Failed to update user: {errors}");
            }

            return await BaseResponse<string>.SuccessAsync("User updated successfully");
        }

        public async Task<BaseResponse<string>> DeleteUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return await BaseResponse<string>.FailureAsync("User not found");

            user.IsActive = false;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return await BaseResponse<string>.FailureAsync($"Failed to deactivate user: {errors}");
            }

            return await BaseResponse<string>.SuccessAsync("User deactivated successfully");
        }

        public async Task<BaseResponse<bool>> CheckPasswordAsync(ApplicationUser user, string password)
        {
            var isValid = await _userManager.CheckPasswordAsync(user, password);
            return await BaseResponse<bool>.SuccessAsync(isValid);
        }

        public async Task<BaseResponse<string>> UpdatePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return await BaseResponse<string>.FailureAsync("User not found");

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return await BaseResponse<string>.FailureAsync($"Failed to change password: {errors}");
            }

            return await BaseResponse<string>.SuccessAsync("Password updated successfully");
        }

        public async Task<BaseResponse<UserStatistics>> GetUserStatisticsAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return await BaseResponse<UserStatistics>.FailureAsync(null, "User not found");

            var enrollments = await _unitOfWork.Enrollments.GetAsync(e => e.UserId == userId);
            var quizAttempts = await _unitOfWork.QuizAttempts.GetAsync(q => q.UserId == userId);
            var badges = await _unitOfWork.EmployeeBadges.GetAsync(eb => eb.UserId == userId);

            var completedCourses = enrollments.Count(e => e.Status == "Completed");
            var activeEnrollments = enrollments.Count(e => e.Status == "Active");
            var passedQuizzes = quizAttempts.Count(q => q.Passed == true);
            var averageScore = quizAttempts.Any() ? quizAttempts.Average(q => q.Score ?? 0) : 0;

            var lastActivity = GetLastActivity(enrollments, quizAttempts);

            var stats = new UserStatistics
            {
                UserId = user.Id,
                UserName = user.FullName,
                TotalPoints = user.Points,
                CompletedCourses = completedCourses,
                ActiveEnrollments = activeEnrollments,
                BadgesCount = badges.Count,
                QuizAttempts = quizAttempts.Count,
                PassedQuizzes = passedQuizzes,
                AverageQuizScore = (decimal)Math.Round(averageScore, 2),
                LastActivity = lastActivity
            };

            return await BaseResponse<UserStatistics>.SuccessAsync(stats);
        }

        public async Task<BaseResponse<int>> GetUserTotalPointsAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return await BaseResponse<int>.FailureAsync(0, "User not found");

            return await BaseResponse<int>.SuccessAsync(user.Points);
        }

        public async Task<BaseResponse<int>> GetUserCompletedCoursesAsync(string userId)
        {
            var enrollments = await _unitOfWork.Enrollments.GetAsync(e => e.UserId == userId);
            var count = enrollments.Count(e => e.Status == "Completed");
            return await BaseResponse<int>.SuccessAsync(count);
        }

        public async Task<BaseResponse<int>> GetUserBadgesCountAsync(string userId)
        {
            var badges = await _unitOfWork.EmployeeBadges.GetAsync(eb => eb.UserId == userId);
            return await BaseResponse<int>.SuccessAsync(badges.Count);
        }

       
        public async Task<List<ApplicationUser>> BulkCreateUsersAsync(List<ApplicationUser> users, string defaultPassword)
        {
            var createdUsers = new List<ApplicationUser>();
            var errors = new List<string>();

            foreach (var user in users)
            {
                try
                {
                    var request = user.Adapt<CreateUserRequest>();
                    var createResult = await CreateUserAsync(request, defaultPassword);
                    if (createResult.IsSuccess && createResult.Data != null)
                    {
                        var createdUser = await GetUserByIdAsync(createResult.Data);
                        if (createdUser != null)
                            createdUsers.Add(createdUser.Data);
                    }
                }
                catch (Exception ex)
                {
                    errors.Add($"Failed to create user {user.Email}: {ex.Message}");
                }
            }

            if (errors.Any())
            {
                throw new InvalidOperationException($"Bulk creation completed with errors: {string.Join("; ", errors)}");
            }

            return createdUsers;
        }

        public async Task<string> GenerateBulkImportTemplateAsync()
        {
            var template = new StringBuilder();
            template.AppendLine("FirstName,LastName,Email,JobTitle,CompanyId");
            template.AppendLine("John,Doe,john.doe@company.com,Software Engineer,1");
            template.AppendLine("Jane,Smith,jane.smith@company.com,Product Manager,1");
            return template.ToString();
        }

        private DateTime? GetLastActivity(List<Enrollment> enrollments, List<QuizAttempt> quizAttempts)
        {
            var lastEnrollment = enrollments.MaxBy(e => e.EnrolledAt)?.EnrolledAt;
            var lastQuizAttempt = quizAttempts.MaxBy(q => q.AttemptDate)?.AttemptDate;

            if (lastEnrollment.HasValue && lastQuizAttempt.HasValue)
                return lastEnrollment > lastQuizAttempt ? lastEnrollment : lastQuizAttempt;

            return lastEnrollment ?? lastQuizAttempt;
        }
    }
}