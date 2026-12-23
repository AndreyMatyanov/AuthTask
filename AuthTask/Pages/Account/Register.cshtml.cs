using AuthTask.DTOs;
using AuthTask.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuthTask.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly IAuthService authService;

        public RegisterModel(IAuthService authService)
        {
            this.authService = authService;
        }

        [BindProperty]
        public RegisterRequest Input { get; set; } = new();
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var result = await authService.RegisterAsync(Input);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToPage("/Account/Login");
            }

            if (result.Error == ErrorKind.EmailTaken)
            {
                ModelState.AddModelError("Input.Email", result.Message);
            }
            else
            {
                ModelState.AddModelError(string.Empty, result.Message);
            }

            return Page();
        }
    }
}
