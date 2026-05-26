using System.ComponentModel.DataAnnotations;

namespace _111.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Role { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Login { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
