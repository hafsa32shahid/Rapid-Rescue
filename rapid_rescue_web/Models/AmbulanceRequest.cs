using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rapid_rescue_web.Models
{
    public class AmbulanceRequest
    {
        [Key]
        public int RequestId { get; set; }

        [Required, StringLength(100)]
        public string HospitalName { get; set; }

        [Required, StringLength(200)]
        public string HospitalAddress { get; set; }

        [Required, Phone]
        public string CustomerMobile { get; set; }

        [Required, StringLength(200)]
        public string PickupAddress { get; set; }

        [Required]
        public string RequestType { get; set; } // Emergency or Non-Emergency

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        public int? AssignedAmbulanceId { get; set; }
        public int? AssignedDriverId { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public Users User { get; set; } = null!;

        // New fields for workflow
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Assigned, EnRoute, Completed

        // Optional: store location for tracking
        public double? CurrentLatitude { get; set; }
        public double? CurrentLongitude { get; set; }
    }
}
