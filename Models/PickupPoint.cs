using System.ComponentModel.DataAnnotations;

namespace _111.Models
{
    public class PickupPoint
    {
        public int Id { get; set; }

        [Required]
        public string Address { get; set; } = string.Empty;
    }
}
