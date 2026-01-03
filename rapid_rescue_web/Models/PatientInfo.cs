using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace rapid_rescue_web.Models
{
    public class PatientInfo
    {
        [Key]
        public int PatientInfoId { get; set; }

        [Required]
        public int UserId { get; set; } 

        [ForeignKey("UserId")]
        public Users? User { get; set; } 

        [Required]
        [StringLength(200)]
        public string Address { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [Required]
        public int Age { get; set; }

        [StringLength(500)]
        public string MedicalCondition { get; set; }

        [StringLength(500)]
        public string Allergies { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
