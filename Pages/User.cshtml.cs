using EvgeshaXT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace EvgeshaXT.Pages;

public class UserModel : PageModel
{
    ApplicationContext context;
    readonly IStringLocalizer<SharedResource> _localizer;
    public bool IsNotFound { get; private set; } = false;
    public string ErrorMessage { get; private set; } = "";
    public string? UserName { get; private set; } = "";
    public UserModel(ApplicationContext db, IStringLocalizer<SharedResource> localizer)
    {
        context = db;
        _localizer = localizer;
    }
    public async void OnGet(string nickname)
    {
        User? user = await context.Users.FirstOrDefaultAsync(u => u.Nickname.ToLower() == nickname.ToLower());
        if (user == null)
        {
            IsNotFound = true;
            ErrorMessage = _localizer["UserPageErrorNotFound"];
            UserName = "Not Found";

            return;
        }

        UserName = user.Nickname;
    }
}
