using EvgeshaXT.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace EvgeshaXT.Pages;

public class SignUpModel : PageModel
{
    ApplicationContext context;
    readonly IStringLocalizer<SharedResource> _localizer;
    public string ErrorMessage { get; private set; } = "";
    public SignUpModel(ApplicationContext db, IStringLocalizer<SharedResource> localizer)
    {
        context = db;
        _localizer = localizer;
    }
    public IActionResult OnGet()
    {        
        if (User.Identity?.IsAuthenticated == true) return Redirect("/");
        return Page();
    }
    public async Task<IActionResult> OnPost(string nickname, string password, string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(nickname) || string.IsNullOrWhiteSpace(password)) return Page();
        if (!Regex.IsMatch(nickname, @"\A[A-Za-z0-9_]+\z"))
        {
            ErrorMessage = _localizer["SignUpPageErrorNicknameCanOnlyContainLettersNumbersAndUnderscores"];
            return Page();
        }
        if (await context.Users.AnyAsync(u => u.Nickname.ToLower() == nickname.ToLower()))
        {
            ErrorMessage = _localizer["SignUpPageErrorAUserWithThatNicknameIsAlreadyTaken"];
            return Page();
        }
        if (password != confirmPassword)
        {
            ErrorMessage = _localizer["SignUpPageErrorThePasswordsDoNotMatch"];
            return Page();
        }
        if (nickname.Length > 24)
        {
            ErrorMessage = _localizer["SignUpPageErrorNicknameIsTooLong"];
            return Page();
        }
        if (password.Length > 128)
        {
            ErrorMessage = _localizer["SignUpPageErrorPasswordIsTooLong"];
            return Page();
        }

        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
        User user = new()
        {
            Nickname = nickname,
            Password = hashedPassword
        };

        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
        Console.WriteLine($"info: {DateTime.Now} A new user has registered: {nickname} ({user.Id})");

        Claim[] claims =
        [
            new Claim(ClaimTypes.Name, user.Nickname),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        ];
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
        Console.WriteLine($"info: {DateTime.Now} The user has logged in: {nickname} ({user.Id})");

        return Redirect("/");
    }
}