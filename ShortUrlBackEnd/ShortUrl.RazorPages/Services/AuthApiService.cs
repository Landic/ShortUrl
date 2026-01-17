using ShortUrl.RazorPages.Models;
using ShortUrl.RazorPages.Services.Interfaces;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ShortUrl.RazorPages.Services
{
    public class AuthApiService : IAuthApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthApiService> _logger;
        private readonly string _apiBaseUrl;

        public AuthApiService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<AuthApiService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
            _apiBaseUrl = _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7001";
        }

        public async Task<AuthResult> LoginAsync(string username, string password)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var request = new { Name = username, Password = password };
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{_apiBaseUrl}/api/Auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var resultJson = await response.Content.ReadAsStringAsync();
                    var authDto = JsonSerializer.Deserialize<AuthResultDto>(resultJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (authDto != null)
                    {
                        return AuthResult.Success(authDto.Token, authDto.Name, authDto.Role);
                    }
                }

                _logger.LogWarning("Login failed for user {Username}", username);
                return AuthResult.Failure("Invalid username or password");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error during login for user {Username}", username);
                return AuthResult.Failure("Unable to connect to authentication service");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during login for user {Username}", username);
                return AuthResult.Failure("An unexpected error occurred");
            }
        }

        public async Task<OperationResult> RegisterAsync(string username, string password)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var request = new { Name = username, Password = password };
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{_apiBaseUrl}/api/Auth/register", content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("User {Username} registered successfully", username);
                    return OperationResult.Success();
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                var errorResponse = JsonSerializer.Deserialize<ErrorResponse>(errorContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                _logger.LogWarning("Registration failed for user {Username}: {Error}", username, errorResponse?.Message);
                return OperationResult.Failure(errorResponse?.Message ?? "Registration failed");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error during registration for user {Username}", username);
                return OperationResult.Failure("Unable to connect to registration service");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during registration for user {Username}", username);
                return OperationResult.Failure("An unexpected error occurred");
            }
        }
        private class AuthResultDto
        {
            public string Token { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
        }

        private class ErrorResponse
        {
            public string Message { get; set; } = string.Empty;
        }
    }
}
