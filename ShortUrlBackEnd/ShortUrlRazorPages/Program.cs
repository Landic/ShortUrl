using Microsoft.AspNetCore.Authentication.Cookies;
using ShortUrl.RazorPages.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        options.SlidingExpiration = true;
    });

builder.Services.AddScoped<AuthApiService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ApiClient>();

builder.Services.AddAuthorization();

builder.Services.AddHttpClient();

var app = builder.Build();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

// Настройка маршрутизации по умолчанию на Login
app.MapRazorPages();

app.MapGet("/", async context =>
{
    if (context.User.Identity?.IsAuthenticated == true)
    {
        context.Response.Redirect("/Index");
    }
    else
    {
        context.Response.Redirect("/Login");
    }
});

app.Run();