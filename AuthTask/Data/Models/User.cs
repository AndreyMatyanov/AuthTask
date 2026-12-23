using System.ComponentModel.DataAnnotations;

namespace AuthTask.Data.Models
{
    public class User
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = String.Empty;

        [MaxLength(256)]
        public string Email { get; set; } = String.Empty;
        public string PasswordHash { get; set; } = String.Empty;
        public UserStatus Status { get; set; } = UserStatus.Unverified;
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public string? ConfirmationToken { get; set; }

        [MaxLength(32)]
        public string? ResetPasswordToken { get; set; }
        public DateTime? ResetPasswordTokenCreatedAt { get; set; }
    }
}
