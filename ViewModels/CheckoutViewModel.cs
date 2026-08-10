using System.ComponentModel.DataAnnotations;

namespace FurniStore.ViewModels
{
    public class CheckoutViewModel
    {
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
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        public bool CreateAccount { get; set; }

        public bool ShipDifferentAddress { get; set; }

        public string? OrderNotes { get; set; }

        public string? CouponCode { get; set; }
    }
}