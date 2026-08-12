using System.ComponentModel.DataAnnotations;

namespace FurniStore.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }
        [Required]
        public int Quantity { get; set; }
    }
}