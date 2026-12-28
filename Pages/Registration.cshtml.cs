using EvgeshaXT.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EvgeshaXT.Pages;

public class RegistrationModel : PageModel
{
    ApplicationContext context;
    public RegistrationModel(ApplicationContext db) => context = db;
    public string ErrorMessage { get; private set; } = "";
    public async Task<IActionResult> OnPost(string login, string password, string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password)) return Page();
        if (password != confirmPassword)
        {
            ErrorMessage = "The passwords do not match";
            return Page();
        }
        if (await context.Users.AnyAsync(u => u.Nickname == login))
        {
            ErrorMessage = "A user with that nickname is already taken";
            return Page();
        }

        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
        User user = new()
        {
            Nickname = login,
            Password = hashedPassword
        };

        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
        Console.WriteLine($"info: {DateTime.Now} A new user has registered: {login} ({user.Id})");

        Claim[] claims =
        [
            new Claim(ClaimTypes.Name, user.Nickname),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        ];
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
        Console.WriteLine($"info: {DateTime.Now} The user has logged in: {login} ({user.Id})");

        return RedirectToPage("/index");
    }
}