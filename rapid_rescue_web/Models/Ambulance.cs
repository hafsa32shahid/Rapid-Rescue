using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Crudwork.Models
{
    public class Ambulance
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string AmbulanceNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ModelName { get; set; } = string.Empty;

        [StringLength(50)]
        public string Status { get; set; } = "Available"; // Available / InService / Maintenance

        public string? EquipmentLevel { get; set; }
        public string? CurrentStatusNote { get; set; }

        public string? PhotoPath { get; set; }

        [NotMapped]
        public IFormFile? PhotoFile { get; set; }
    }
}
