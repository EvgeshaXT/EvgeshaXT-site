using EvgeshaXT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EvgeshaXT.Pages.Ru;

public class LoginModel : PageModel
{
    ApplicationContext context;
    public LoginModel(ApplicationContext db) => context = db;
    public async Task<IActionResult> OnPost(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password)) return Page();

        User? user = await context.Users.FirstOrDefaultAsync(u => u.Nickname == login);
        if (user == null) return Page();
        if (!BCrypt.Net.BCrypt.Verify(password, user.Password)) return Page();
        
        Console.WriteLine($"info: {DateTime.Now} The user has logged in: {login} ({user.Id}) ");

        return RedirectToPage("/index");
    }
}