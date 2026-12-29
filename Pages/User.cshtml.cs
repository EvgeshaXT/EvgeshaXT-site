using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace EvgeshaXT.Pages;

public class UserModel : PageModel
{
    public string? UserName { get; private set; } = "";
    public async Task<IActionResult> OnGet()
    {       
        UserName = User.FindFirst(ClaimTypes.Name)?.Value;
        return Page();
    }
}
