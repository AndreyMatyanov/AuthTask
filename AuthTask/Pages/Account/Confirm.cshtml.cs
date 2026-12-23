using AuthTask.DTOs;
using AuthTask.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuthTask.Pages.Account
{
    public class ConfirmModel : PageModel
    {
        private readonly IAuthService authService;
        public OperationResult? Result { get; set; }
        public ConfirmModel(IAuthService authService)
        {
            this.authService = authService;
        }
        public async Task OnGetAsync(string? token)
        {
            Result = await authService.ConfirmEmailAsync(token ?? "");
        }
    }
}
