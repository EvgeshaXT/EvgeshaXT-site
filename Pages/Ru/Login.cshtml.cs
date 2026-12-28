using EvgeshaXT.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EvgeshaXT.Pages.Ru;

public class LoginModel : PageModel
{
    ApplicationContext context;
    public LoginModel(ApplicationContext db) => context = db;
    public string ErrorMessage { get; private set; } = "";
    public IActionResult OnGet()
    {        
        if (User.Identity?.IsAuthenticated == true) return RedirectToPage("/index");
        return Page();
    }
    public async Task<IActionResult> OnPost(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password)) return Page();

        User? user = await context.Users.FirstOrDefaultAsync(u => u.Nickname == login);
        if (user == null)
        {
            ErrorMessage = "Пользователь не найден";
            return Page();
        }
        if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
        {
            ErrorMessage = "Неверный пароль";
            return Page();
        }
        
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