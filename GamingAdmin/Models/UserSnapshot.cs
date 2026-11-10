using System.ComponentModel.DataAnnotations;

namespace GamingAdmin.Models
{
    public class UserSnapshot
    {
        [Key] //pk
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
