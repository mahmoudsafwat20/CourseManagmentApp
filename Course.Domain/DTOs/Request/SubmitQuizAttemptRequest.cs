using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Domain.DTOs.Request
{
    public class SubmitQuizAttemptRequest
    {
        [Required]
        [MinLength(1, ErrorMessage = "At least one answer is required")]
        public Dictionary<int, string> Answers { get; set; } = new Dictionary<int, string>();
    }
}
