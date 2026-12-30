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
    public string? UserName { get; private set; }
    public string? AvatarUrl { get; private set; }
    public UserModel(ApplicationContext db, IStringLocalizer<SharedResource> localizer)
    {
        context = db;
        _localizer = localizer;
    }
    public void OnGet(string nickname)
    {
        User? user = context.Users.FirstOrDefault(u => u.Nickname.ToLower() == nickname.ToLower());
        if (user == null)
        {
            IsNotFound = true;
            ErrorMessage = _localizer["UserPageErrorNotFound"];
            UserName = "Not Found";

            return;
        }

        UserName = user.Nickname;
        AvatarUrl = $"/users/avatars/{user.AvatarFileName}";
    }

    public async Task<IActionResult> OnPost(string nickname, IFormFile avatar)
    {
        if (avatar == null || avatar.Length == 0)
        {
            ErrorMessage = "Error code: 1";
            return Redirect("/");
        }
        if (!avatar.ContentType.StartsWith("image/"))
        {
            ErrorMessage = "Error code: 2";
            return Redirect("/");;
        }

        User? user = await context.Users.FirstOrDefaultAsync(u => u.Nickname.ToLower() == nickname.ToLower());
        if (user == null)
        {
            ErrorMessage = "Error code: 3";
            return Redirect("/");;
        }
        
        string fileName = $"{user.Nickname}{Path.GetExtension(avatar.FileName)}";
        string filePath = $"wwwroot/users/avatars/{fileName}";

        using FileStream stream = new(filePath, FileMode.Create);
        await avatar.CopyToAsync(stream);
        
        user.AvatarFileName = fileName;
        await context.SaveChangesAsync();

        return RedirectToPage(new { nickname });
    }
}
