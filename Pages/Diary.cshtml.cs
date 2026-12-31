using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace EvgeshaXT.Pages;

public class DiaryModel : PageModel
{
    public bool IsEvgeshaxtUser { get; private set; } = false;
    public void OnGet()
    {
        IsEvgeshaxtUser = User.Identity?.IsAuthenticated == true && User.FindFirstValue(ClaimTypes.Name) == "EvgeshaXT";
    }
}