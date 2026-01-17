using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShortUrl.RazorPages.Models;
using ShortUrl.RazorPages.Services;

namespace ShortUrl.RazorPages.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly AuthApiService _authApi;

        public RegisterModel(AuthApiService authApi)
        {
            _authApi = authApi;
        }

        [BindProperty]
        public RegisterViewModel RegisterData { get; set; } = new();

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                await _authApi.RegisterAsync(RegisterData);
                return RedirectToPage("Login");
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = "Пользователь уже существует или ошибка регистрации";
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