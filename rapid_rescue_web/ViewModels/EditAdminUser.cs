using System.ComponentModel.DataAnnotations;

namespace rapid_rescue_web.ViewModels
{
    public class EditAdminrUser
    {
        public int UserId { get; set; }

        [Required, StringLength(50)]
        public string FirstName { get; set; }

        [Required, StringLength(50)]
        public string LastName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public int RoleId { get; set; }
    }
}
