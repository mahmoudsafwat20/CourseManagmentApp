using System.ComponentModel.DataAnnotations;

namespace CourseManagment.CORE.DTOs.Request
{
    public class CompanyDTO
    {
        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Email { get; set; } = null!;

        public int? SubscriptionId { get; set; }


    }
}
