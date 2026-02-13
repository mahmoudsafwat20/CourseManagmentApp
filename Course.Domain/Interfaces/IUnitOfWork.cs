using Course.Domain.Interfaces.Repo;
using Course.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Badge> Badges { get; }
        IRepository<Certificate> Certificates { get; }
        IRepository<Company> Companies { get; }
        IRepository<Course.Domain.Models.Course> Courses { get; }
        IRepository<EmployeeBadge> EmployeeBadges { get; }
        IRepository<Enrollment> Enrollments { get; }
        IRepository<Lesson> Lessons { get; }
        IRepository<Notification> Notifications { get; }
        IRepository<PointTransaction> PointTransactions { get; }
        IRepository<Question> Questions { get; }
        IRepository<Quiz> Quizzes { get; }
        IRepository<QuizAttempt> QuizAttempts { get; }
        IRepository<Subscription> Subscriptions { get; }
        IRepository<LeaderboardEntry> LeaderboardEntries { get; }
        IRepository<CertificateTemplate> CertificateTemplates { get; }
        IRepository<Webhook> Webhooks { get; }
        IRepository<WebhookDelivery> WebhookDeliveries { get; }
        // IRepository<Integration> Integrations { get; }
        IRepository<Report> Reports { get; }

        int Complete();
        Task<int> CompleteAsync();
    }
}
