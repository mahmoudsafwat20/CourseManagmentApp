using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Domain.DTOs.Request
{
    public class UpdateProgressRequest
    {
        [Required]
        [Range(0, 100, ErrorMessage = "Progress must be between 0 and 100")]
        public decimal Progress { get; set; }
    }
}
