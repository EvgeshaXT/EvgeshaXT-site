using EvgeshaXT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace EvgeshaXT.Pages;

public class DiaryModel : PageModel
{
    ApplicationContext context;
    public bool IsEvgeshaXT { get; private set; } = false;
    public Entry[] Entries { get; private set; } = Array.Empty<Entry>();
    public DiaryModel(ApplicationContext db) => context = db;
    public void OnGet()
    {
        IsEvgeshaXT = User.Identity?.IsAuthenticated == true && User.FindFirstValue(ClaimTypes.Name) == "EvgeshaXT";
        Entries = [.. context.Entries.OrderByDescending(e => e.DateTime)];
    }
}