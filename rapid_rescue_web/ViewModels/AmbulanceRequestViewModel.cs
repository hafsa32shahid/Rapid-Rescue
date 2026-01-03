using System.ComponentModel.DataAnnotations;

public class AmbulanceRequestViewModel
{
    [Required, StringLength(100)]
    public string HospitalName { get; set; }

    [Required, StringLength(200)]
    public string HospitalAddress { get; set; }

    [Required, Phone]
    public string CustomerMobile { get; set; }

    [Required, StringLength(200)]
    public string PickupAddress { get; set; }

    [Required]
    public string RequestType { get; set; }
}
