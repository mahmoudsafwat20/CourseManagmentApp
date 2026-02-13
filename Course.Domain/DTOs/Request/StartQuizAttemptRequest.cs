using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Domain.DTOs.Request
{
    public class StartQuizAttemptRequest
    {
        [Required]
        public string UserId { get; set; } = null!;

        [Required]
        public int QuizId { get; set; }

        public int? Score { get; set; }

        public DateTime AttemptDate { get; set; } = DateTime.UtcNow;

        public bool Passed { get; set; }
    }
}
