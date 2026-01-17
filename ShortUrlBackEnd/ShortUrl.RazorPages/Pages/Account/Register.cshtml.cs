using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShortUrl.RazorPages.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShortUrl.RazorPages.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly IAuthApiService _authService;

        public RegisterModel(IAuthApiService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public RegisterInputModel Input { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var result = await _authService.RegisterAsync(Input.Name, Input.Password);

            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = "Registration successful! Please login.";
                return RedirectToPage("/Account/Login");
            }

            TempData["ErrorMessage"] = result.ErrorMessage ?? "Registration failed. Please try again.";
            return Page();
        }

        public class RegisterInputModel
        {
            [Required(ErrorMessage = "Username is required")]
            [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
            [Display(Name = "Username")]
            public string Name { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required")]
            [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Please confirm your password")]
            [DataType(DataType.Password)]
            [Display(Name = "Confirm Password")]
            [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }
    }
}