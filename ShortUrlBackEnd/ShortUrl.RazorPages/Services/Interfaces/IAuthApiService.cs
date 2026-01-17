using ShortUrl.RazorPages.Models;

namespace ShortUrl.RazorPages.Services.Interfaces
{
    public interface IAuthApiService
    {
        Task<AuthResult> LoginAsync(string username, string password);
        Task<OperationResult> RegisterAsync(string username, string password);
    }
}