using EvgeshaXT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EvgeshaXT.Pages;

public class UserModel : PageModel
{
    ApplicationContext context;
    public new User? User { get; private set; }
    public string? UserName { get; private set; } = "";
    public UserModel(ApplicationContext db) => context = db;
    public async Task<IActionResult> OnGet(string nickname)
    {        
        User = await context.Users.FirstOrDefaultAsync(u => u.Nickname == nickname);
        if (User == null) return Redirect("/");

        UserName = User.Nickname;
        return Page();
    }
}
