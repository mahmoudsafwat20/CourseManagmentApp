using Course.Domain.Identity;

namespace CourseManagment.CORE.DTOs.Response
{
    public class BulkImportResponse
    {
        public int TotalProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<ApplicationUser> CreatedUsers { get; set; } = new();
    }
}
