using AuthTask.Data.Models;

namespace AuthTask.DTOs
{
    public record UserResponse
    {
        public int Id { get; init; }
        public string Name { get; init; } = String.Empty;
        public string Email { get; init; } = String.Empty;
        public UserStatus Status { get; init; }
        public DateTime RegisteredAt { get; init; }
        public DateTime? LastLoginAt { get; init; }
    }
}
