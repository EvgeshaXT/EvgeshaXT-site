using EvgeshaXT.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace EvgeshaXT.Pages;

public class SignInModel : PageModel
{
    ApplicationContext context;
    readonly IStringLocalizer<SharedResource> _localizer;
    public string ErrorMessage { get; private set; } = "";
    public SignInModel(ApplicationContext db, IStringLocalizer<SharedResource> localizer)
    {
        context = db;
        _localizer = localizer;
    }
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
            ErrorMessage = _localizer["SignInPageErrorUserNotFound"];
            return Page();
        }
        if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
        {
            ErrorMessage = _localizer["SignInPageErrorIncorrectPassword"];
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