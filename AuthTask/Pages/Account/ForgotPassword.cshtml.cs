using AuthTask.DTOs;
using AuthTask.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.IdentityModel.Tokens;

namespace AuthTask.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly IAuthService authService;

        public ForgotPasswordModel(IAuthService authService)
        {
            this.authService = authService;
        }

        [BindProperty]
        public ForgotPasswordRequest Input { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var result = await authService.RequestPasswordResetAsync(Input.Email);
            TempData["Success"] = result.Message;
            return RedirectToPage("/Account/Login");
        }

    }
}
