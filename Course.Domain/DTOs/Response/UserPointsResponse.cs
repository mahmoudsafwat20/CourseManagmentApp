using Course.Domain.Models;

namespace CourseManagment.CORE.DTOs.Response
{
    public class UserPointsResponse
    {
        public int TotalPoints { get; set; }
        public List<PointTransaction> Transactions { get; set; } = new();
    }
}
