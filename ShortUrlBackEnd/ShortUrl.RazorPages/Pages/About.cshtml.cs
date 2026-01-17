using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ShortUrl.RazorPages.Pages
{
    public class AboutModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private static string _description = @"URL Shortener Algorithm

            This application uses a Base-62 encoding approach to generate short, unique, and non-predictable URLs.

            How it works:

            When a new URL is added, it is first stored in the database and receives a unique numeric identifier.
            To avoid exposing sequential IDs, a fixed offset is added to this value.
            The resulting number is then processed by a custom hashing function, which makes it difficult to guess or enumerate other links.
            After hashing, the value is converted to a Base-62 string using lowercase letters, uppercase letters, and digits.
            For consistency and better readability, the generated code is padded to a minimum length of six characters.
            This short code is then stored and used to handle all future redirects.

            Example flow:

            Database ID: 1  
            After offset: 100001  
            After hashing: 2459234567  
            Base-62 encoded value: aB3xY9  
            Final short URL: short.ly/aB3xY9

            Why this approach is used:

            The generated short URLs are non-sequential, which helps protect against simple enumeration attacks.
            Uniqueness is guaranteed by database constraints, so collisions are not possible.
            Base-62 encoding keeps URLs compact and user-friendly.
            The algorithm is lightweight and provides fast encoding and decoding, making it suitable for high-traffic scenarios.";


        public AboutModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        [Required]
        [MinLength(50, ErrorMessage = "Description must be at least 50 characters")]
        public string Description { get; set; } = _description;

        public bool IsAdmin { get; set; }

        public void OnGet()
        {
            IsAdmin = User.IsInRole("Admin");
            Description = _description;
        }

        public IActionResult OnPost()
        {
            IsAdmin = User.IsInRole("Admin");

            if (!IsAdmin)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _description = Description;
            TempData["SuccessMessage"] = "Description updated successfully!";

            return RedirectToPage();
        }
    }
}
