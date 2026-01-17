using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShortUrl.RazorPages.Models;
using ShortUrl.RazorPages.Services;
using System.IdentityModel.Tokens.Jwt;

namespace ShortUrl.RazorPages.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AuthApiService _authApi;

        public LoginModel(AuthApiService authApi)
        {
            _authApi = authApi;
        }

        [BindProperty]
        public LoginViewModel LoginData { get; set; } = new();

        public string ErrorMessage { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                var loginResponse = await _authApi.LoginAsync(LoginData);

                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(loginResponse.Token);

                var claims = jwt.Claims.ToList();
                claims.Add(new Claim("access_token", loginResponse.Token));

                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal);

                return RedirectToPage("/Index");
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = "Неверное имя пользователя или пароль";
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка: {ex.Message}";
                return Page();
            }
        }
    }
}