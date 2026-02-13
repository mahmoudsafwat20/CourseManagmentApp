using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Coures.API.Migrations
{
    public partial class Seed_Independent_Data : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // CertificateTemplates
            migrationBuilder.Sql(@"
                INSERT INTO CertificateTemplates (Name, TemplateHtml, IsActive)
                VALUES 
                (N'Basic Completion', N'<h1>Congratulations!</h1><p>You completed the course.</p>', 1),
                (N'Excellence Award', N'<h1>Outstanding!</h1><p>Awarded with Excellence</p>', 1),
                (N'Mastery Certificate', N'<h1>Master Certified</h1><p>Expert level achieved</p>', 1);
            ");

            // Badges
            migrationBuilder.Sql(@"
                INSERT INTO Badges (Name, Description)
                VALUES 
                (N'Beginner Learner', N'Started your first course'),
                (N'Course Finisher', N'Completed a full course'),
                (N'Quiz Champion', N'Scored 90%+ on a quiz'),
                (N'Active Student', N'Enrolled in 3+ courses'),
                (N'Point Collector', N'Reached 500+ points');
            ");

            // Subscriptions
            migrationBuilder.Sql(@"
                INSERT INTO Subscriptions (PlanName, StartDate, EndDate, IsActive)
                VALUES 
                (N'Basic Plan', '2025-01-01', '2025-12-31', 1),
                (N'Premium Plan', '2025-02-01', '2026-01-31', 1);
            ");

            // Companies – IDs ثابتة عشان نضمن ما يتغيرش
            migrationBuilder.Sql(@"
               SET IDENTITY_INSERT Companies ON;

    INSERT INTO Companies (CompanyId, Name, Email, CreatedAt)
    VALUES 
    (1, N'TechVision Academy', N'info@techvision.academy', GETUTCDATE()),
    (2, N'Business Leaders Hub', N'contact@businesshub.training', GETUTCDATE()),
    (3, N'Creative Minds Institute', N'hello@creativeminds.edu', GETUTCDATE());

    SET IDENTITY_INSERT Companies OFF;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Companies");
            migrationBuilder.Sql("DELETE FROM Subscriptions");
            migrationBuilder.Sql("DELETE FROM Badges");
            migrationBuilder.Sql("DELETE FROM CertificateTemplates");
        }
    }
}