using System.ComponentModel.DataAnnotations;

namespace EventTicketing.Web.Models
{
    public class UserRole
    {
        [Key]
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;

    }
}
