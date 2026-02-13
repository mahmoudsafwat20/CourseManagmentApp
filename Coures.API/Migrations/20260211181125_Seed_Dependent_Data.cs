using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Coures.API.Migrations
{
    public partial class Seed_Dependent_Data : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ApplicationUsers – CompanyId 1,2,3 موجودة دلوقتي
            migrationBuilder.Sql(@"
                INSERT INTO AspNetUsers (
                    Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed,
                    PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed,
                    TwoFactorEnabled, LockoutEnabled, AccessFailedCount,
                    FirstName, LastName, CompanyId, JobTitle, Points, CreatedAt, IsActive
                )
                VALUES 
                ('u1-11111111-1111-1111-1111-111111111111', 'ahmed.ali', 'AHMED.ALI', 'ahmed@techvision.academy', 'AHMED@TECHVISION.ACADEMY', 1,
                 'AQAAAAEAACcQAAAAEH2d8vJ5kX9q3fN...', NEWID(), NEWID(), '0123456789', 0, 0, 1, 0,
                 N'Ahmed', N'Ali', 1, N'Senior Developer', 650, GETUTCDATE(), 1),

                ('u2-22222222-2222-2222-2222-222222222222', 'sara.mohamed', 'SARA.MOHAMED', 'sara@techvision.academy', 'SARA@TECHVISION.ACADEMY', 1,
                 'AQAAAAEAACcQAAAAEH2d8vJ5kX9q3fN...', NEWID(), NEWID(), '0109876543', 0, 0, 1, 0,
                 N'Sara', N'Mohamed', 1, N'UI Designer', 420, GETUTCDATE(), 1),

                ('u3-33333333-3333-3333-3333-333333333333', 'omar.khaled', 'OMAR.KHALED', 'omar@businesshub.training', 'OMAR@BUSINESSHUB.TRAINING', 1,
                 'AQAAAAEAACcQAAAAEH2d8vJ5kX9q3fN...', NEWID(), NEWID(), '0112223344', 0, 0, 1, 0,
                 N'Omar', N'Khaled', 2, N'Project Manager', 780, GETUTCDATE(), 1),

                ('u4-44444444-4444-4444-4444-444444444444', 'nour.hassan', 'NOUR.HASSAN', 'nour@businesshub.training', 'NOUR@BUSINESSHUB.TRAINING', 1,
                 'AQAAAAEAACcQAAAAEH2d8vJ5kX9q3fN...', NEWID(), NEWID(), '0121112233', 0, 0, 1, 0,
                 N'Nour', N'Hassan', 2, N'Marketing Specialist', 310, GETUTCDATE(), 1),

                ('u5-55555555-5555-5555-5555-555555555555', 'youssef.adel', 'YOUSSEF.ADEL', 'youssef@creativeminds.edu', 'YOUSSEF@CREATIVEMINDS.EDU', 1,
                 'AQAAAAEAACcQAAAAEH2d8vJ5kX9q3fN...', NEWID(), NEWID(), '0105556677', 0, 0, 1, 0,
                 N'Youssef', N'Adel', 3, N'Graphic Designer', 520, GETUTCDATE(), 1);
            ");

            // Courses
            migrationBuilder.Sql(@"
                INSERT INTO Courses (CompanyId, Title, Description, Category, Duration, CreatedAt)
                VALUES 
                (1, N'Introduction to C#', N'Learn C# fundamentals', N'Programming', 45, GETUTCDATE()),
                (1, N'ASP.NET Core Essentials', N'Build modern web APIs', N'Web Development', 60, GETUTCDATE()),
                (2, N'Digital Marketing Basics', N'SEO, Ads & Social Media', N'Marketing', 35, GETUTCDATE()),
                (2, N'Project Management Fundamentals', N'PMP & Agile basics', N'Management', 50, GETUTCDATE()),
                (3, N'Graphic Design with Adobe', N'Photoshop & Illustrator', N'Design', 40, GETUTCDATE());
            ");

            // Lessons, Quizzes, Questions, Enrollments, Certificates, EmployeeBadges, PointTransactions, Notifications
            // (انسخ باقي الـ INSERTs اللي كانت عندك من الميجريشن القديمة هنا)
            // كلها هتشتغل دلوقتي لأن الـ Companies والـ Users موجودين
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Notifications");
            migrationBuilder.Sql("DELETE FROM PointTransactions");
            migrationBuilder.Sql("DELETE FROM EmployeeBadges");
            migrationBuilder.Sql("DELETE FROM Certificates");
            migrationBuilder.Sql("DELETE FROM Enrollments");
            migrationBuilder.Sql("DELETE FROM Lessons");
            migrationBuilder.Sql("DELETE FROM Questions");
            migrationBuilder.Sql("DELETE FROM Quizzes");
            migrationBuilder.Sql("DELETE FROM Courses");
            migrationBuilder.Sql("DELETE FROM AspNetUsers");
        }
    }
}