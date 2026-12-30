using EvgeshaXT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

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
        if (user.AvatarFileName != null) AvatarUrl = $"/users/avatars/{user.AvatarFileName}";
    }

    public async Task<IActionResult> OnPost(string nickname, IFormFile avatar)
    {
        if (User.Identity?.IsAuthenticated == false) return RedirectToPage("/SignIn");

        if (avatar == null || avatar.Length == 0) return RedirectToPage(new { nickname });
        if (avatar.Length > 4 * 1024 * 1024) return RedirectToPage(new { nickname });
        if (!avatar.ContentType.StartsWith("image/")) return RedirectToPage(new { nickname });

        User? user = await context.Users.FirstOrDefaultAsync(u => u.Nickname.ToLower() == nickname.ToLower());
        if (user == null) return RedirectToPage(new { nickname });

        int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (currentUserId != user.Id) return RedirectToPage("/SignIn");
        
        string fileName = $"{user.Nickname}{Path.GetExtension(avatar.FileName)}";
        string filePath = $"wwwroot/users/avatars/{fileName}";

        try
        {
            using FileStream stream = new(filePath, FileMode.Create);
            await avatar.CopyToAsync(stream);

            user.AvatarFileName = fileName;
            await context.SaveChangesAsync();
        }
        catch
        {
            throw;
        }
        
        return RedirectToPage(new { nickname });
    }
}
