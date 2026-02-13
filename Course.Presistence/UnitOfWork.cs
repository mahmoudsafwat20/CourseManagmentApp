using Course.Domain.Interfaces;
using Course.Domain.Interfaces.Repo;
using Course.Domain.Models;
using Course.Persistence;
using Course.Presistence.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Presistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;

            Badges = new Repositories<Badge>(_context);
            Certificates = new Repositories<Certificate>(_context);
            Companies = new Repositories<Company>(_context);
            Courses = new Repositories<Course.Domain.Models.Course>(_context);
            EmployeeBadges = new Repositories<EmployeeBadge>(_context);
            Enrollments = new Repositories<Enrollment>(_context);
            Lessons = new Repositories<Lesson>(_context);
            Notifications = new Repositories<Notification>(_context);
            PointTransactions = new Repositories<PointTransaction>(_context);
            Questions = new Repositories<Question>(_context);
            Quizzes = new Repositories<Quiz>(_context);
            QuizAttempts = new Repositories<QuizAttempt>(_context);

            Subscriptions = new Repositories<Subscription>(_context);
            LeaderboardEntries = new Repositories<LeaderboardEntry>(_context);
            CertificateTemplates = new Repositories<CertificateTemplate>(_context);
            Webhooks = new Repositories<Webhook>(_context);
            WebhookDeliveries = new Repositories<WebhookDelivery>(_context);
            //Integrations = new Repositories<Integration>(_context);

        }
        public IRepository<Badge> Badges { get; }

        public IRepository<Certificate> Certificates { get; }

        public IRepository<Company> Companies { get; }

        public IRepository<Domain.Models.Course> Courses { get; }

        public IRepository<EmployeeBadge> EmployeeBadges { get; }

        public IRepository<Enrollment> Enrollments { get; }

        public IRepository<Lesson> Lessons { get; }

        public IRepository<Notification> Notifications { get; }

        public IRepository<PointTransaction> PointTransactions { get; }

        public IRepository<Question> Questions { get; }

        public IRepository<Quiz> Quizzes { get; }

        public IRepository<QuizAttempt> QuizAttempts { get; }

        public IRepository<Subscription> Subscriptions { get; }

        public IRepository<LeaderboardEntry> LeaderboardEntries { get; }

        public IRepository<CertificateTemplate> CertificateTemplates { get; }

        public IRepository<Webhook> Webhooks { get; }

        public IRepository<WebhookDelivery> WebhookDeliveries { get; }

        public IRepository<Report> Reports { get; }

        public int Complete() => _context.SaveChanges();

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}
