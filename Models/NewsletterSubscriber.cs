using System.ComponentModel.DataAnnotations;

namespace FurniStore.Models
{
    public class NewsletterSubscriber
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }
    }
}