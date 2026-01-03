using rapid_rescue_web.Models;

public class UserProfileViewModel
{
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public PatientInfo PatientInfo { get; set; }
}
