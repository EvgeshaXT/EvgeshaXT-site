using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EvgeshaXT.Pages;

[Authorize(Policy = "EvgeshaXTOnly")]
public class NewEntryModel : PageModel
{
    public async Task<IActionResult> OnPostAsync(DateTime entryDateTime, string entryText)
    {
        return RedirectToPage("/Diary");
    }
}