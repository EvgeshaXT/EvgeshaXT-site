using EvgeshaXT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EvgeshaXT.Pages;

[Authorize(Policy = "EvgeshaXTOnly")]
public class NewEntryModel : PageModel
{
    ApplicationContext context;
    public NewEntryModel(ApplicationContext db) => context = db;
    public async Task<IActionResult> OnPostAsync(DateTime entryDateTime, string entryText)
    {
        Entry entry = new()
        {
            DateTime = entryDateTime,
            Text = entryText
        };
        await context.Entries.AddAsync(entry);
        await context.SaveChangesAsync();

        return RedirectToPage("/diary");
    }
}