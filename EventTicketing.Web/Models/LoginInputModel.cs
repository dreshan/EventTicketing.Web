using System.ComponentModel.DataAnnotations;

namespace EventTicketing.Web.Models
{
    public class LoginInputModel
    {
        [Required(ErrorMessage = "Username or Email is required.")]
        [Display(Name = "Username or Email")]
        public string Identifier { get; set; }

        // Required: Captures the password input
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        // Optional: Used to set cookie persistence
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}
