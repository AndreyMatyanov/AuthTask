using AuthTask.DTOs;
using AuthTask.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace AuthTask.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly IAuthService authService;

        public LoginModel(IAuthService authService)
        {
            this.authService = authService;
        }

        [BindProperty]
        public LoginRequest Input { get; set; } = new();

        public IActionResult OnGet()
        {
            if(User.Identity?.IsAuthenticated == true)
            {
                Response.Redirect("/Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            var result = await authService.LoginAsync(Input);
            
            if(!result.Success || result.Value == null)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return Page();
            }

            var user = result.Value;

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Name),
                new(ClaimTypes.Email, user.Email)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, 
                new ClaimsPrincipal(identity));

            return RedirectToPage("/Index");
        }
    }
}
