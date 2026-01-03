using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RapidRescue.Data;

namespace rapid_rescue_web.Models
{
    public class Driver
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(150, ErrorMessage = "Full name cannot exceed 150 characters.")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "License number is required.")]
        [StringLength(100, ErrorMessage = "License number cannot exceed 100 characters.")]
        public string LicenseNumber { get; set; } = null!;

        [Required(ErrorMessage = "Contact number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [StringLength(20, ErrorMessage = "Contact number cannot exceed 20 characters.")]
        public string ContactNumber { get; set; } = null!;


        public string Status { get; set; } 

        // Link to the Users table
        [Required]
        public int UserId { get; set; }  // foreign key

        [ForeignKey("UserId")]
        public Users User { get; set; } = null!; // navigation property

        // Stored relative path (e.g. "/images/drivers/abc.jpg")
        public string? PhotoPath { get; set; }
    }
}
