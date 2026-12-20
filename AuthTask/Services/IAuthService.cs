using AuthTask.DTOs;

namespace AuthTask.Services
{
    public interface IAuthService
    {
        Task<OperationResult> RegisterAsync(RegisterRequest request);
        Task<OperationResult<UserResponse>> LoginAsync(LoginRequest request);
        Task<OperationResult> ConfirmEmailAsync(string token);

    }
}
