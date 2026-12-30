using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Localization;

namespace EvgeshaXT.Pages;

public class IndexModel : PageModel
{
    readonly IStringLocalizer<SharedResource> _localizer;
    public string DayPartMessage { get; private set; } = "";
    public IndexModel(IStringLocalizer<SharedResource> localizer) => _localizer = localizer;

    public void OnGet()
    {
        DateTime time = DateTime.UtcNow;

        if (time.Hour >= 22 || time.Hour < 6) DayPartMessage = _localizer["IndexPageNight"];
        else if (time.Hour >= 6 && time.Hour < 12) DayPartMessage = _localizer["IndexPageMorning"];
        else if (time.Hour >= 12 && time.Hour < 17) DayPartMessage = _localizer["IndexPageDay"];
        else if (time.Hour >= 17 && time.Hour < 22) DayPartMessage = _localizer["IndexPageEvening"];
    }
}
