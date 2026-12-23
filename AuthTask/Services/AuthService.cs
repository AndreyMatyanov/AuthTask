using AuthTask.Data;
using AuthTask.Data.Models;
using AuthTask.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Buffers.Text;
using System.Security.Cryptography;
using System.Net;
using AuthTask.Services.Email;

namespace AuthTask.Services
{
    public class AuthService : IAuthService
    {
        private TimeSpan ResetTokenLifetime = TimeSpan.FromHours(1);
        private const int UniqueIndexViolation = 2601;
        private const int UniqueConstraintViolation = 2627;

        private readonly AppDbContext context;
        private readonly ILogger<AuthService> logger;
        private readonly PasswordHasher<User> hasher = new();
        private readonly IServiceScopeFactory scopeFactory;
        private readonly LinkGenerator linkGenerator;
        private readonly IHttpContextAccessor httpContextAccessor;

        public AuthService(AppDbContext context, ILogger<AuthService> logger,
            IServiceScopeFactory scopeFactory, LinkGenerator linkGenerator, 
            IHttpContextAccessor httpContextAccessor)
        {
            this.context = context;
            this.logger = logger;
            this.scopeFactory = scopeFactory;
            this.linkGenerator = linkGenerator;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> IsResetTokenValidAsync(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            var user = await context.Users
                .AsNoTracking()
                .Where(u => u.ResetPasswordToken == token)
                .FirstOrDefaultAsync();

            if (user is null)
            {
                return false;
            }

            var createdAt = user.ResetPasswordTokenCreatedAt;
            if (createdAt is null || createdAt + ResetTokenLifetime < DateTime.UtcNow)
            {
                return false;
            }

            return true;
        }

        public async Task<OperationResult> ConfirmEmailAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return OperationResult.Fail(ErrorKind.InvalidToken, "Confirmation token is required");
            }

            var user = await context.Users.FirstOrDefaultAsync(u => u.ConfirmationToken == token);

            if (user == null)
            {
                return OperationResult.Fail(ErrorKind.InvalidToken, "Invalid confirmation token");
            }

            if (user.Status == UserStatus.Active)
            {
                return OperationResult.Fail(ErrorKind.InvalidToken, "Email is already confirmed");
            }

            if (user.Status == UserStatus.Blocked)
            {
                return OperationResult.Fail(ErrorKind.UserBlocked, "User is blocked");
            }

            try
            {
                user.Status = UserStatus.Active;
                user.ConfirmationToken = null;
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to confirm email for user {Email}", user.Email);
                return OperationResult.Fail(ErrorKind.Unexpected, "Email confirmation failed, please try again later");
            }
            return OperationResult.Ok("Email confirmed successfully");
        }

        public async Task<OperationResult<UserResponse>> LoginAsync(LoginRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return OperationResult<UserResponse>.Fail(ErrorKind.InvalidCredentials, "Invalid email or password");
            }

            var verification = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) != PasswordVerificationResult.Failed;

            if (!verification)
            {
                return OperationResult<UserResponse>.Fail(ErrorKind.InvalidCredentials, "Invalid email or password");
            }

            if (user.Status == UserStatus.Blocked)
            {
                return OperationResult<UserResponse>.Fail(ErrorKind.UserBlocked, "User is blocked");
            }

            try
            {
                user.LastLoginAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to login for user {Email}", request.Email);
                return OperationResult<UserResponse>.Fail(ErrorKind.Unexpected, "Login failed, please try again later");
            }

            return OperationResult<UserResponse>.Ok(ToResponse(user));
        }

        public async Task<OperationResult> RegisterAsync(RegisterRequest request)
        {
            var user = new User
            {
                Name = request.Name.Trim(),
                Email = request.Email.Trim().ToLowerInvariant(),
                ConfirmationToken = GenerateToken()
            };
            user.PasswordHash = hasher.HashPassword(user, request.Password);

            try
            {
                context.Users.Add(user);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (IsDuplicateEmail(ex))
            {
                logger.LogInformation("Registration failed, duplicate e-mail {Email}", user.Email);
                return OperationResult.Fail(ErrorKind.EmailTaken, "This email is already registered");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Registration failed for {Email}", request.Email);
                return OperationResult.Fail(ErrorKind.Unexpected, "Registration failed, please try again later");
            }
            logger.LogInformation("User {Email} is registered successfully", request.Email);

            var link = linkGenerator.GetUriByPage(
                httpContextAccessor.HttpContext!, "/Account/Confirm", handler: null, values: new { token = user.ConfirmationToken }
                );

            var message = new EmailMessage(
                user.Email,
                user.Name,
                "Confirm your e-mail",
                $"<p>Hello, {user.Name}</p>" +
                $"<p><a href=\"{link}\">Confirm your e-mail</a></p>"
                );

            _ = Task.Run(async () =>
            {
                try
                {
                    using var scope = scopeFactory.CreateScope();
                    var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
                    await sender.SendAsync(message, CancellationToken.None);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to send e-mail to {To}", message.To);
                }
            });
            return OperationResult.Ok("Registration success. Check your e-mail.");
        }

        public async Task<OperationResult> RequestPasswordResetAsync(string email)
        {
            email = email.Trim().ToLowerInvariant();

            var result = OperationResult.Ok("We have send a reset link");

            var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user is null)
            {
                return result;
            }

            var token = GenerateToken();

            try
            {
            user.ResetPasswordToken = token;
            user.ResetPasswordTokenCreatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Request of reset password failed for {Email}", user.Email);
                return OperationResult.Fail(ErrorKind.Unexpected, "Request of reset password failed, please try again later");
            }

            var link = linkGenerator.GetUriByPage(
                httpContextAccessor.HttpContext!,
                "/Account/ResetPassword",
                handler: null,
                values: new { token });

            var message = new EmailMessage(
                user.Email,
                user.Name,
                "Confirm your e-mail",
                $"<p>Hello, {user.Name}</p>" +
                $"<p><a href=\"{link}\">Reset your password</a></p>" +
                "<p>The link is valid for 1 hour. If you did not ask for it, ignore this e-mail.</p>"
                );

            _ = Task.Run(async () =>
            {
                try
                {
                    using var scope = scopeFactory.CreateScope();
                    var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
                    await sender.SendAsync(message, CancellationToken.None);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to send e-mail to {To}", message.To);
                }
            });

            return result;
        }

        public async Task<OperationResult> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.ResetPasswordToken == request.Token);
            if (user == null)
            {
                return OperationResult<UserResponse>.Fail(ErrorKind.InvalidToken, "This link has already been used, or it contains an error.");
            }

            try
            {
                user.PasswordHash = hasher.HashPassword(user, request.Password);
                user.ResetPasswordToken = null;
                user.ResetPasswordTokenCreatedAt = null;
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Reset password failed for {Email}", user.Email);
                return OperationResult.Fail(ErrorKind.Unexpected, "Reset password failed, please try again later");
            }

            return OperationResult.Ok("Password has been changed. You can sign in.");
        }

        private static string GenerateToken()
        {
            byte[] token = RandomNumberGenerator.GetBytes(32);
            return Base64Url.EncodeToString(token);
        }

        private static bool IsDuplicateEmail(DbUpdateException ex) =>
            ex.InnerException is SqlException sql
            && (sql.Number == UniqueIndexViolation || sql.Number == UniqueConstraintViolation);

        private static UserResponse ToResponse(User u) => new()
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Status = u.Status,
            RegisteredAt = u.RegisteredAt,
            LastLoginAt = u.LastLoginAt
        };
    }
}
