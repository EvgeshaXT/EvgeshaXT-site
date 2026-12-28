using EvgeshaXT.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Globalization;

WebApplicationBuilder? builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationContext>();
builder.Services.AddRazorPages().AddViewLocalization();
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();

WebApplication? app = builder.Build();

app.UseStaticFiles();

app.Use(async (context, next) =>
{
    string culture = DetermineCulture(context);

    CultureInfo cultureInfo = new(culture);
    CultureInfo.CurrentCulture = cultureInfo;
    CultureInfo.CurrentUICulture = cultureInfo;

    await next();
});

app.MapRazorPages();

VideoManager.Initialize();

app.Run();

string DetermineCulture(HttpContext context)
{
    // 1. ?culture=
    string? queryCulture = context.Request.Query["culture"];
    if (queryCulture == "ru" || queryCulture == "en")
    {
        SaveCultureToCookie(context, queryCulture);

        // Removing ?culture= from URL
        IEnumerable<string> query = context.Request.Query.Where(kv => kv.Key != "culture").Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value.ToString())}");
        string newUrl = context.Request.Path + (query.Any() ? $"?{string.Join("&", query)}" : "");
        context.Response.Redirect(newUrl);

        return queryCulture;
    }

    // 2. Cookie
    string? cookieCulture = context.Request.Cookies["culture"];
    if (cookieCulture == "ru" || cookieCulture == "en") return cookieCulture;

    // 3. else
    string browserCulture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
    string culture;

    if (browserCulture == "ru" || browserCulture == "be" || browserCulture == "uk") culture = "ru";
    else culture = "en";

    SaveCultureToCookie(context, culture);
    return culture;
}

void SaveCultureToCookie(HttpContext context, string culture)
{
    CookieOptions options = new()
    {
        MaxAge = TimeSpan.FromDays(400),
        HttpOnly = true,
        IsEssential = true
    };

    context.Response.Cookies.Append("culture", culture, options);
}