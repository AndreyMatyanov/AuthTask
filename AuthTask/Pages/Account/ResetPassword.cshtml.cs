using AuthTask.DTOs;
using AuthTask.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuthTask.Pages.Account
{
    public class ResetPasswordModel : PageModel
    {

        private readonly IAuthService authService;

        [BindProperty]
        public ResetPasswordRequest Input { get; set; } = new();

        public ResetPasswordModel(IAuthService authService, ILogger<ResetPasswordModel> logger)
        {
            this.authService = authService;
        }
        public async Task<IActionResult> OnGetAsync(string? token)
        {
            bool isTokenValid = await authService.IsResetTokenValidAsync(token);

            if (string.IsNullOrWhiteSpace(token) || !isTokenValid)
            {
                TempData["Error"] = "This link has already been used, or it contains an error.";
                return RedirectToPage("/Account/Login");
            }

            Input.Token = token;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            OperationResult result = await authService.ResetPasswordAsync(Input);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToPage("/Account/Login");
            }

            if (result.Error == ErrorKind.InvalidToken)
            {
                TempData["Error"] = result.Message;
                return RedirectToPage("/Account/Login");
            }

            return RedirectToPage("/Account/Login");
        }
    }
}
