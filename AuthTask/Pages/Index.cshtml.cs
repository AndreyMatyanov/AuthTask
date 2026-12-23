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

        public Task<IActionResult> OnPostBlockAsync(List<int> selectedIds) =>
            RunAsync(() => userService.BlockUsersAsync(selectedIds));

        public Task<IActionResult> OnPostUnblockAsync(List<int> selectedIds) =>
            RunAsync(() => userService.UnblockUsersAsync(selectedIds));

        public Task<IActionResult> OnPostDeleteAsync(List<int> selectedIds) =>
            RunAsync(() => userService.DeleteUsersAsync(selectedIds));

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
