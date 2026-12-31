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
    public bool IsCurrentUser => User.Identity?.IsAuthenticated == true && UserName == User.FindFirstValue(ClaimTypes.Name);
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
        if (!await CheckImageFormat(avatar)) return RedirectToPage(new { nickname });

        User? user = await context.Users.FirstOrDefaultAsync(u => u.Nickname.ToLower() == nickname.ToLower());
        if (user == null) return RedirectToPage(new { nickname });

        int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (currentUserId != user.Id) return RedirectToPage("/SignIn");
        
        string fileName = $"{user.Id}{Path.GetExtension(avatar.FileName)}";
        string filePath = $"wwwroot/users/avatars/{fileName}";

        try
        {
            Directory.GetFiles("wwwroot/users/avatars")
                .Where(file => Path.GetFileNameWithoutExtension(file) == user.Id.ToString())
                .ToList()
                .ForEach(System.IO.File.Delete);
                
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

    static async Task<bool> CheckImageFormat(IFormFile avatar)
    {
        using Stream stream1 = avatar.OpenReadStream();
        byte[] header = new byte[8];
        int totalRead = 0;

        while (totalRead < header.Length)
        {
            int read = await stream1.ReadAsync(header.AsMemory(totalRead));
            if (read == 0) break;

            totalRead += read;
        }

        string hex = Convert.ToHexString(header, 0, totalRead);

        if (hex.StartsWith("89504E470D0A1A0A")) return true; // PNG
        if (hex.StartsWith("FFD8FF")) return true; // JPEG
        return false;
    }
}
