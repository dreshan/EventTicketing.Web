using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace EventTicketing.Web.Models
{
    public class RegisterInputModel
    {
        [Required, Display(Name = "First Name")] public string FirstName { get; set; }
        [Required, Display(Name = "Last Name")] public string LastName { get; set; }
        [Required, StringLength(50, MinimumLength = 5)] public string Username { get; set; }
        [Required, EmailAddress] public string Email { get; set; }
        [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8)] public string Password { get; set; }
        [DataType(DataType.Password), Compare("Password")] public string ConfirmPassword { get; set; }
        [Required] public string UserRole { get; set; } = "Customer";
    }

    public class RegisterViewModel
    {
        public RegisterInputModel Input { get; set; } = new RegisterInputModel();
        public List<SelectListItem> AvailableRoles { get; set; } = new List<SelectListItem>();
    }

}
