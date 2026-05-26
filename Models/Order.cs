using System.ComponentModel.DataAnnotations;

namespace _111.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public string ProductArticle { get; set; } = string.Empty;

        public Product? Product { get; set; }

        public DateTime OrderDate { get; set; }

        public DateTime DeliveryDate { get; set; }

        public string PickupPointAddress { get; set; } = string.Empty;

        public string ClientFullName { get; set; } = string.Empty;

        public int ReceiveCode { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
