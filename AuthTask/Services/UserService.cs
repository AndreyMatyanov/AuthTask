using AuthTask.Data;
using AuthTask.Data.Models;
using AuthTask.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AuthTask.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext context;
        private readonly ILogger<UserService> logger;

        public UserService(AppDbContext context, ILogger<UserService> logger)
        {
            this.context = context;
            this.logger = logger;
        }
        public async Task<OperationResult<int>> BlockUsersAsync(IReadOnlyCollection<int> ids)
        {
            return await UpdateUserStatusAsync(ids, UserStatus.Blocked);
        }

        public async Task<OperationResult<int>> DeleteUnverifiedAsync()
        {
            try
            {
                int count = await context.Users
                    .Where(u => u.Status == UserStatus.Unverified)
                    .ExecuteDeleteAsync();
                
                return OperationResult<int>.Ok(count, $"Deleted {count} unverified user(s)");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to delete unverified users");
                return OperationResult<int>.Fail(ErrorKind.Unexpected, "Operation failed, please try again later");
            }
        }

        public async Task<OperationResult<int>> DeleteUsersAsync(IReadOnlyCollection<int> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return OperationResult<int>.Ok(0, "Nothing selected");
            }

            try
            {
                int count = await context.Users
                    .Where(u => ids.Contains(u.Id))
                    .ExecuteDeleteAsync();

                return OperationResult<int>.Ok(count, $"Deleted {count} user(s)");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to delete users");
                return OperationResult<int>.Fail(ErrorKind.Unexpected, "Operation failed, please try again later");
            }
        }

        public async Task<IEnumerable<UserResponse>> GetAllUsersAsync()
        {
            return await context.Users
                .AsNoTracking()
                .OrderByDescending(u => u.LastLoginAt)
                .ThenBy(u => u.Id)
                .Select(u => new UserResponse
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Status = u.Status,
                    RegisteredAt = u.RegisteredAt,
                    LastLoginAt = u.LastLoginAt
                }).ToListAsync();
        }

        public async Task<UserResponse?> GetUserByIdAsync(int id)
        {
            return await context.Users
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new UserResponse
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Status = u.Status,
                    RegisteredAt = u.RegisteredAt,
                    LastLoginAt = u.LastLoginAt
                })
                .FirstOrDefaultAsync();
        }

        public async Task<OperationResult<int>> UnblockUsersAsync(IReadOnlyCollection<int> ids)
        {
            return await UpdateUserStatusAsync(ids, UserStatus.Active, onlyFrom: UserStatus.Blocked);
        }

        private async Task<OperationResult<int>> UpdateUserStatusAsync(
            IReadOnlyCollection<int> ids, 
            UserStatus newStatus,
            UserStatus? onlyFrom = null
            )
        {
            if (ids == null || ids.Count == 0)
            {
                return OperationResult<int>.Ok(0, "Nothing selected");
            }

            try
            {
                var query = context.Users.Where(u => ids.Contains(u.Id));

                if (onlyFrom != null)
                {
                    var from = onlyFrom.Value;
                    query = query.Where(u => u.Status == from);
                }
                else
                {
                    query = query.Where(u => u.Status != newStatus);
                }

                int count = await query.ExecuteUpdateAsync(s => s.SetProperty(u => u.Status, newStatus));

                return OperationResult<int>.Ok(count, $"Status changed to {newStatus} for {count} user(s)");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to set status {Status}", newStatus);
                return OperationResult<int>.Fail(ErrorKind.Unexpected, "Operation failed, please try again later");
            }
        }
        
    }
}
