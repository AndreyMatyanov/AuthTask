using AuthTask.DTOs;

namespace AuthTask.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponse>> GetAllUsersAsync();
        Task<UserResponse?> GetUserByIdAsync(int id);
        Task<OperationResult<int>> DeleteUsersAsync(IReadOnlyCollection<int> ids);
        Task<OperationResult<int>> BlockUsersAsync(IReadOnlyCollection<int> ids);
        Task<OperationResult<int>> UnblockUsersAsync(IReadOnlyCollection<int> ids);
        Task<OperationResult<int>> DeleteUnverifiedAsync();
    }
}
