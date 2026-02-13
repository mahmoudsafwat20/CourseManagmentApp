using Course.Domain.Identity;

namespace CourseManagment.CORE.DTOs.Request
{
    public class BulkImportRequest
    {
        public List<ApplicationUser> Users { get; set; } = new();
        public string DefaultPassword { get; set; } = null!;
    }
}
