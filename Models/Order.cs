using System.ComponentModel.DataAnnotations;

namespace FurniStore.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string Country { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string? CompanyName { get; set; }

        [Required]
        public string Address { get; set; }

        public string? Apartment { get; set; }

        [Required]
        public string StateCountry { get; set; }

        [Required]
        public string PostalZip { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        public string? OrderNotes { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}