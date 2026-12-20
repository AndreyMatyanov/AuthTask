using System.ComponentModel.DataAnnotations;

namespace AuthTask.DTOs
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Enter your name")]
        [StringLength(100, ErrorMessage = "Name is too long (max 100 characters)")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your e-mail")]
        [EmailAddress(ErrorMessage = "Enter a valid e-mail address")]
        [StringLength(256, ErrorMessage = "E-mail is too long (max 256 characters)")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter a password")]
        [StringLength(128, ErrorMessage = "Password is too long (max 128 characters")]
        public string Password { get; set; } = string.Empty;
    }
}
