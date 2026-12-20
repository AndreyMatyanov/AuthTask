using AuthTask.DTOs;

namespace AuthTask.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponse>> GetAllUsersAsync();
        Task<UserResponse?> GetUserById(int id);
        Task<bool> DeleteUsersAsync(IReadOnlyCollection<int> ids);
        Task<bool> BlockUsersAsync(IReadOnlyCollection<int> ids);
        Task<bool> UnBlockUsersAsync(IReadOnlyCollection<int> ids);

    }
}
