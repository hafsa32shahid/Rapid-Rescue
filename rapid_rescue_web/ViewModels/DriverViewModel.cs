using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace rapid_rescue_web.Models.ViewModels
{
    public class DriverViewModel
    {
        public int UserId { get; set; }  // for identifying the driver record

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

        [Display(Name = "Driver Photo")]
        public IFormFile? Photo { get; set; }

        public string? ExistingPhotoPath { get; set; } // for showing existing photo in edit form
    }
}
