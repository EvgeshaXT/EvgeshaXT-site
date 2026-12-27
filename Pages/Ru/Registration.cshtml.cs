using EvgeshaXT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EvgeshaXT.Pages.Ru;

public class RegistrationModel : PageModel
{
    ApplicationContext context;
    public RegistrationModel(ApplicationContext db) => context = db;
    public async Task<IActionResult> OnPost(string login, string password, string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password)) return Page();
        if (password != confirmPassword) return Page();
        if (await context.Users.AnyAsync(u => u.Nickname == login)) return Page();

        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
        User user = new()
        {
            Nickname = login,
            Password = hashedPassword
        };

        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
        Console.WriteLine($"info: {DateTime.Now} A new user has registered: {login} ({user.Id})");

        return RedirectToPage("/index");
    }
}