using Course.Domain.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Domain.Models
{
    public class EmployeeBadge
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public int BadgeId { get; set; }

        public DateTime AwardedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser User { get; set; } = null!;
        public Badge Badge { get; set; } = null!;
    }
}
