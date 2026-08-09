using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models
{
    public class ContactModel
    {
        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a message.")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Message should be at least 10 characters.")]
        public string Message { get; set; } = string.Empty;
    }
}
