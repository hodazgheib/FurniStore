using System.ComponentModel.DataAnnotations;

namespace FurniStore.Models
{
    public class Coupon
    {
        public int Id { get; set; }

        [Required]
        public string Code { get; set; }

        [Range(0, 100)]
        public decimal DiscountPercentage { get; set; }
    }
}