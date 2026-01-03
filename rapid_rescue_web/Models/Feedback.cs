using System;
using System.ComponentModel.DataAnnotations;

namespace Rescue.Models
{
    public class Feedback
    {
        public int Id { get; set; }

        [Required]
        public string Message { get; set; }

        [Required]
        public string UserName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
