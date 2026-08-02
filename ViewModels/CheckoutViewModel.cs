using System.ComponentModel.DataAnnotations;

namespace FurniStore.ViewModels
{
    public class CheckoutViewModel
    {
        [Required]
        public string CustomerName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Address { get; set; }
        public string? CouponCode { get; set; }
    }
}