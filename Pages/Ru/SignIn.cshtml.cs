using EvgeshaXT.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EvgeshaXT.Pages.Ru;

public class SignInModel : PageModel
{
    ApplicationContext context;
    public SignInModel(ApplicationContext db) => context = db;
    public string ErrorMessage { get; private set; } = "";
    public IActionResult OnGet()
    {        
        if (User.Identity?.IsAuthenticated == true) return RedirectToPage("/index");
        return Page();
    }
    public async Task<IActionResult> OnPost(string nickname, string password)
    {
        if (string.IsNullOrWhiteSpace(nickname) || string.IsNullOrWhiteSpace(password)) return Page();

        User? user = await context.Users.FirstOrDefaultAsync(u => u.Nickname == nickname);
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
        Console.WriteLine($"info: {DateTime.Now} The user has logged in: {nickname} ({user.Id})");

        return RedirectToPage("/index");
    }
}