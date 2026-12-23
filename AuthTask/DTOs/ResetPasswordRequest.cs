using System.ComponentModel.DataAnnotations;

namespace AuthTask.DTOs
{
    public class ForgotPasswordRequest
    {

        [Required(ErrorMessage = "Enter your e-mail")]
        [EmailAddress(ErrorMessage = "Enter a valid e-mail address")]
        [StringLength(256, ErrorMessage = "E-mail is too long (max 256 characters)")]
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest
    {
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter a password")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Repeat the password")]
        [StringLength(128, ErrorMessage = "Password is too long (max 128 characters)")]
        [Compare(nameof(Password), ErrorMessage="Password do not match")]
        public string RepeatPassword { get; set; } = string.Empty;
    }
}
