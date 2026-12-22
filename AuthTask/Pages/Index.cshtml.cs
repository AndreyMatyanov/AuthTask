using AuthTask.DTOs;
using AuthTask.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuthTask.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IUserService userService;

        public IndexModel(IUserService userService)
        {
            this.userService = userService;
        }

        public IReadOnlyList<UserResponse> Users { get; set; } = [];
        public async Task OnGetAsync()
        {
            Users = (await userService.GetAllUsersAsync()).ToList();
        }

        public Task<IActionResult> OnPostBlockAsync(List<int> ids) =>
            RunAsync(() => userService.UnblockUsersAsync(ids));

        public Task<IActionResult> OnPostUnblockAsync(List<int> ids) =>
            RunAsync(() => userService.BlockUsersAsync(ids));

        public Task<IActionResult> OnPostDeleteAsync(List<int> ids) =>
            RunAsync(() => userService.DeleteUsersAsync(ids));

        public Task<IActionResult> OnPostDeleteUnverifiedAsync() =>
            RunAsync(() => userService.DeleteUnverifiedAsync());

        public async Task<IActionResult> RunAsync(Func<Task<OperationResult<int>>> action)
        {
            var result = await action();
            if (!result.Success)
            {
                TempData["Error"] = result.Message;
            }
            else
            {
                TempData["Success"] = result.Message;
            }
            return RedirectToPage();
        }
    }
}
