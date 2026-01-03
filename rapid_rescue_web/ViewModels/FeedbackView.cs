using System;
using System.ComponentModel.DataAnnotations;

namespace Rescue.Models
{
    public class FeedbackView
    {
        [Required(ErrorMessage = "Name is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
