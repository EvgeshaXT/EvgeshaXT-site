using EvgeshaXT.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System.Globalization;
using System.Security.Claims;

WebApplicationBuilder? builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationContext>();
builder.Services.AddRazorPages(options => { options.Conventions.Add(new CultureRouteConvention()); }).AddViewLocalization();
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.AccessDeniedPath = "/"; // TO DO: /access-denied page
    options.LoginPath = "/signin";
    options.LogoutPath = "/signout";
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("EvgeshaXTOnly", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim(ClaimTypes.Name, "EvgeshaXT");
    });
});

WebApplication? app = builder.Build();

app.UseStaticFiles();

CultureInfo[] supportedCultures =
[
    new CultureInfo("en"),
    new CultureInfo("ru"),
    new CultureInfo("be"),
    new CultureInfo("uk"),
];

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures,
    RequestCultureProviders =
    [
        new QueryStringRequestCultureProvider(),
        new CookieRequestCultureProvider { CookieName = "culture" },
        new AcceptLanguageHeaderRequestCultureProvider()
    ]
});

// 1. ?culture=
app.Use(async (context, next) =>
{
    string? queryCulture = context.Request.Query["culture"];
    if (queryCulture == "ru" || queryCulture == "en")
    {
        SaveCultureToCookie(context, queryCulture);

        // Removing ?culture= from URL
        IEnumerable<string> query = context.Request.Query.Where(kv => kv.Key != "culture").Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value.ToString())}");
        string newUrl = context.Request.Path + (query.Any() ? $"?{string.Join("&", query)}" : "");
        context.Response.Redirect(newUrl);

        return;
    }

    await next();
});

app.Use(async (context, next) =>
{
    string path = context.Request.Path.Value ?? "";
    bool isRuPath = path.StartsWith("/ru", StringComparison.OrdinalIgnoreCase);

    // 2. Cookie
    string? cookieCulture = context.Request.Cookies["culture"];
    if (cookieCulture == "ru" || cookieCulture == "en")
    {
        bool cookieRu = cookieCulture == "ru";
        if (cookieRu && !isRuPath)
        {
            context.Response.Redirect("/ru" + path);
            return;
        }
        if (!cookieRu && isRuPath)
        {
            string newPath = path.Length > 3 ? path[3..] : "/";
            context.Response.Redirect(string.IsNullOrEmpty(newPath) ? "/" : newPath);

            return;
        }
    }
    else
    {
        string browserCulture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        string culture;

        if (browserCulture == "ru" || browserCulture == "be" || browserCulture == "uk") culture = "ru";
        else culture = "en";

        SaveCultureToCookie(context, culture);

        bool cultureRu = culture == "ru";
        if (cultureRu && !isRuPath)
        {
            context.Response.Redirect("/ru" + path);
            return;
        }
        if (!cultureRu && isRuPath)
        {
            string newPath = path.Length > 3 ? path[3..] : "/";
            context.Response.Redirect(string.IsNullOrEmpty(newPath) ? "/" : newPath);

            return;
        }
    }

    string urlCulture = DetermineCulture(context);

    CultureInfo cultureInfo = new(urlCulture);
    CultureInfo.CurrentCulture = cultureInfo;
    CultureInfo.CurrentUICulture = cultureInfo;

    await next();
});

app.MapRazorPages();

VideoManager.Initialize();

app.Run();

string DetermineCulture(HttpContext context)
{
    string path = context.Request.Path.Value ?? "";

    if (path.StartsWith("/ru", StringComparison.OrdinalIgnoreCase)) return "ru";
    return "en";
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

public class CultureRouteConvention : IPageRouteModelConvention
{
    public void Apply(PageRouteModel model)
    {
        foreach (SelectorModel? selector in model.Selectors.ToList())
        {
            string template = selector.AttributeRouteModel!.Template!;
            if (template.StartsWith("ru/") || template == "ru") continue;

            string ruTemplate = template == "" ? "ru" : "ru/" + template;

            model.Selectors.Add(new SelectorModel(selector)
            {
                AttributeRouteModel = new AttributeRouteModel( new Microsoft.AspNetCore.Mvc.RouteAttribute(ruTemplate))
            });
        }
    }
}